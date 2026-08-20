using CommonSavings.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;


namespace CommonSavings.Controllers
{
    [RoutePrefix("PaymentVerification")]
    public class PVController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        GlobalMethods G_Obj = new GlobalMethods();
        Modelclass modelclass = new Modelclass();
        HttpClient _httpClient;
        ProcessPaymentController ppc = new ProcessPaymentController();


        //PaymentVerification/PGReverfication
        [HttpGet]
        [Route("PGReverfication")]
        public async Task<IHttpActionResult> PGReverfication(string groupcode = "", string regno = "", string date = "")
        {
            try
            {
                string pglive = G_Obj.GetSoftControl("PAYMENTGATEWAY").ToString();
                if (string.IsNullOrEmpty(pglive))
                {
                    return BadRequest("Payment Gateway configuration is missing in DB");
                }
                _stringBuilder.Clear();
                _stringBuilder.AppendLine("SELECT * FROM (SELECT S.ROWID, S.TRANDATE, S.ACTUALTIME, S.TRANID TRANID, S.ORDERID ORDERID, S.RESULT ");
                _stringBuilder.AppendLine(", DATEDIFF(MINUTE, CAST(CONVERT(DATETIME, CONVERT(CHAR(8), S.TRANDATE, 112) + ' ' + CONVERT(CHAR(8), S.ACTUALTIME, 108)) AS DATETIME), GETDATE()) ACTUALTIME_NEW ");
                _stringBuilder.AppendLine("FROM SCHEMEPG S WITH(NOLOCK) WHERE TRANDATE > (DATEADD(DAY,-2,GETDATE())) AND ISNULL(RECEIPTNO, '') = '' AND RESULT = 'PENDING'");

                if (!string.IsNullOrEmpty(groupcode) && !string.IsNullOrEmpty(regno))
                {
                    _stringBuilder.AppendLine($"AND GROUPCODE = '{groupcode}' AND REGNO = '{regno}'");
                }
                else if (!string.IsNullOrEmpty(groupcode))
                {
                    _stringBuilder.AppendLine($"AND TRANDATE = '{date}' ");
                }

                _stringBuilder.AppendLine(") X ORDER BY ROWID DESC");
                DataTable dt = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);

                if (dt.Rows.Count == 0)
                {
                    return Content(HttpStatusCode.NotFound, "No records found for the given criteria.");
                }

                if (pglive.Contains("PAYU"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        try
                        {
                            await PayUPending(row["TRANID"].ToString());
                        }
                        catch (Exception Ex)
                        {
                            return Content(HttpStatusCode.BadRequest, $"Error processing transaction {row["TRANID"]}: {Ex.InnerException.Message}");
                        }
                    }

                    return Ok($"{pglive} Reverified Successfully");
                }
                else if (pglive.Contains("PAYTM"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        try
                        {
                            PaytmStatusApi(row["TRANID"].ToString());
                        }
                        catch (Exception Ex)
                        {
                            return Content(HttpStatusCode.BadRequest, $"Error processing transaction {row["TRANID"]}: {Ex.InnerException.Message}");
                        }
                    }
                    return Ok($"{pglive} Reverified Successfully");
                }
                else if (pglive.Contains("RAZORPAY"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        try
                        {
                            if (!string.IsNullOrEmpty(row["ORDERID"].ToString()))
                            {
                                Razorpayreverify(row["ORDERID"].ToString());
                            }
                        }
                        catch (Exception Ex)
                        {
                            return Content(HttpStatusCode.BadRequest, $"Error processing transaction {row["ORDERID"]}: {Ex.InnerException.Message}");
                        }
                    }
                    return Ok($"{pglive} Reverified Successfully");
                    
                }
                else if (pglive.Contains("HDFC"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        try
                        {
                            HDFCreverify(row["ORDERID"].ToString());
                        }
                        catch (Exception Ex)
                        {
                            return Content(HttpStatusCode.BadRequest, $"Error processing transaction {row["ORDERID"]}: {Ex.InnerException.Message}");
                        }
                    }
                    return Ok($"{pglive} Reverified Successfully");
                }
                else if (pglive.Contains("CASHFREE"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        try
                        {
                            Cashfreereverify(row["ORDERID"].ToString());
                        }
                        catch (Exception Ex)
                        {
                            return Content(HttpStatusCode.BadRequest, $"Error processing transaction {row["ORDERID"]}: {Ex.InnerException.Message}");
                        }
                    }
                    return Ok($"{pglive} Reverified Successfully");
                }
                return Content(HttpStatusCode.BadRequest, "Invalid Payment Gateway configuration.");
            }
            catch (Exception Ex)
            {
                return InternalServerError(Ex);
            }
        }


        #region PAYUPAYMENTGATEWAYREVERFICATION
        [HttpGet]
        [Route("PayUPending")]
        public async Task<IHttpActionResult> PayUPending(string tranid)
        {
            try
            {
                if (string.IsNullOrEmpty(tranid))
                {
                    return BadRequest("Transaction ID cannot be null or empty.");
                }

                var result = await VerifyPayUTransaction(tranid);

                if (result == null)
                {
                    return InternalServerError(new Exception("Failed to verify the transaction."));
                }

                if (result["status"].ToString() != "1")
                {
                    await HandleFailedPayments(tranid);
                    //await UpdatePaymentStatus(new List<ChkPayments> { payments });
                    return Content(HttpStatusCode.BadRequest, "Transaction verification failed.");
                }

                var paymentDetails = result["transaction_details"]?[tranid];

                if (paymentDetails == null || paymentDetails["mihpayid"].ToString().ToUpper() == "NOT FOUND")
                {
                    await UpdatePaymentStatus(new List<ChkPayments>
            {
                new ChkPayments { Result = "NOTFOUND", TranId = tranid }
            });
                    return Content(HttpStatusCode.NotFound, "Payment details not found.");
                }

                var payments = new ChkPayments
                {
                    GenerateBy = "STATUSAPI",
                    TranId = paymentDetails["txnid"].ToString(),
                    PaymentId = paymentDetails["mihpayid"].ToString(),
                    PaymentMode = paymentDetails["mode"].ToString(),
                    Result = paymentDetails["status"].ToString().ToUpper()
                };

                if (payments.Result.Contains("SUCCESS"))
                {
                    await ppc.ProcessPayment(payments);
                }
                else
                {
                    await UpdatePaymentStatus(new List<ChkPayments> { payments });
                }

                return Ok(result);
            }
            catch (SqlException sqlEx)
            {
                return InternalServerError(new Exception("A database error occurred while processing your request.", sqlEx));
            }
            catch (Exception Ex)
            {
                return InternalServerError(new Exception("An error occurred while processing the request.", Ex));
            }
        }



        public async Task<JObject> VerifyPayUTransaction(string tranid)
        {
            try
            {
                if (string.IsNullOrEmpty(tranid))
                {
                    throw new ArgumentException("Transaction ID cannot be null or empty.");
                }

                string hashString = $"{G_Obj.appid}|verify_payment|{tranid}|{G_Obj.salt}";
                string hash = modelclass.Generatehash512(hashString);

                var data = new Dictionary<string, string>
        {
            { "key", G_Obj.appid },
            { "command", "verify_payment" },
            { "hash", hash },
            { "var1", tranid }
        };

                using (HttpClient _httpClient = new HttpClient())
                {
                    _httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/x-www-form-urlencoded");
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11;
                    ServicePointManager.DefaultConnectionLimit = 4;
                    ServicePointManager.Expect100Continue = true;

                    HttpResponseMessage response = await _httpClient.PostAsync("https://info.payu.in/merchant/postservice.php?form=2", new FormUrlEncodedContent(data));
                    if (response.IsSuccessStatusCode)
                    {
                        string result = await response.Content.ReadAsStringAsync();
                        return JObject.Parse(result);
                    }

                    return null;
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine($"Error verifying PayU transaction: {Ex.InnerException.Message}");
                return null;
            }
        }

        public async Task UpdatePaymentStatus(List<ChkPayments> payments)
        {
            if (payments == null || payments.Count == 0)
            {
                throw new ArgumentException("Payments list cannot be null or empty.");
            }

            await ppc.statusupdate(payments[0].Result.ToUpper(), payments[0].TranId, payments[0].PaymentMode.ToUpper());
        }

        public async Task HandleFailedPayments(string tranid)
        {
            if (string.IsNullOrEmpty(tranid))
            {
                throw new ArgumentException("Transaction ID cannot be null or empty.");
            }

            var payments = new List<ChkPayments>
                 {
                    new ChkPayments { Result = "NOTFOUND", TranId = tranid }
                 };

            await ppc.statusupdate(payments[0].Result, payments[0].TranId);
        }
        #endregion


        #region PAYTMPAYMENTGATEWAYREVERFICATION
        public void PaytmStatusApi(string tranId)
        {
            if (string.IsNullOrEmpty(tranId))
                return;

            var scheme = ppc.BindSuccessdetails(tranId,"");

            if (scheme == null || !scheme.Any())  
                return;

            foreach (ChkSchemepg schemeItem in scheme)
            {
                string orderId = schemeItem.TRANID?.ToString();
                if (string.IsNullOrEmpty(orderId))
                    continue;

                var parameters = new Dictionary<string, string>
        {
            { "MID", G_Obj.princemid },
            { "ORDERID", orderId }
        };

                string checksum = Paytm.Checksum.generateSignature(parameters, "1");
                parameters.Add("CHECKSUMHASH", checksum);

                string postData = JsonConvert.SerializeObject(parameters);
                string url = "https://secure.paytmpayments.com/order/status";

                try
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11;
                    HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(url);
                    webRequest.Method = "POST";
                    webRequest.ContentType = "application/json";


                    using (var writer = new StreamWriter(webRequest.GetRequestStream()))
                    {
                        writer.Write(postData);
                    }
                    using (var response = webRequest.GetResponse())
                    using (var reader = new StreamReader(response.GetResponseStream()))
                    {
                        string responseData = reader.ReadToEnd();
                        if (!string.IsNullOrEmpty(responseData))
                        {
                            ProcessResponse(responseData, orderId);
                        }
                    }
                }
                catch (WebException webEx)
                {
                    HandleWebException(webEx);
                }
                catch (Exception Ex)
                {
                    Console.WriteLine($"An error occurred: {Ex.InnerException.Message}");
                }
            }
        }

        private void HandleWebException(WebException webEx)
        {
            using (var errorResponse = webEx.Response)
            using (var reader = new StreamReader(errorResponse.GetResponseStream()))
            {
                string error = reader.ReadToEnd();
                Console.WriteLine($"WebException occurred: {error}");
            }
        }

        public void ProcessResponse(string responseData, string orderId)
        {
            JObject responseObject = JObject.Parse(responseData);
            var payments = new ChkPayments
            {
                GenerateBy = "STATUSAPI",
                TranId = responseObject.SelectToken("ORDERID")?.ToString(),
                PaymentId = responseObject.SelectToken("BANKTXNID")?.ToString(),
                Result = responseObject.SelectToken("STATUS")?.ToString(),
                PaymentMode = responseObject.SelectToken("PAYMENTMODE")?.ToString()
            };


            if (payments.TranId?.Trim() == orderId.Trim())
            {
                switch (payments.Result)
                {
                    case "TXN_SUCCESS":
                        ppc.ProcessPayment(payments);

                        break;

                    case "PENDING":
                        break;

                    default:
                        ppc.statusupdate(payments.Result, payments.TranId);
                        break;
                }
            }
        }
        #endregion


        #region RAZORPAYMENTGATEWAYREVERFICATION
        [HttpGet]
        [Route("RazorpayReverify")]
        public async Task<IHttpActionResult> Razorpayreverify(string orderid)
        {
            var paymentsList = new List<ChkPayments>();
            var payments = await FetchPayment(orderid);
            if (payments != null && string.Equals(payments.Result, "success", StringComparison.OrdinalIgnoreCase))
            {
                await ppc.ProcessPayment(payments);
            }
            if (paymentsList.Count <= 0)
            {
               await UpdatePaymentStatus(new List<ChkPayments> { payments });
                //await HandleFailedPayments(orderid);
            }

            return Ok(paymentsList.Count);
        }

        public async Task<ChkPayments> FetchPayment(string orderid)
        {
            using (var client = new HttpClient())
            {
                string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{G_Obj.razorAppId}:{G_Obj.secretKey}"));
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);

                string url = $"https://api.razorpay.com/v1/orders/{orderid}/payments";
                HttpResponseMessage response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JObject.Parse(result);
                    var items = jsonResponse["items"] as JArray;

                    if (items != null && items.Count > 0)
                    {
                        var status = items[0];
                        if (status["status"]?.ToString() == "captured")
                        {
                            return new ChkPayments
                            {
                                GenerateBy = "STATUSAPI",
                                TranId = orderid,
                                PaymentId = status["id"]?.ToString(),
                                PaymentMode = status["method"]?.ToString(),
                                Result = "SUCCESS"
                            };
                        }
                        else
                        {
                            var payments = new ChkPayments
                            {
                                TranId = orderid,
                                PaymentId = status["id"]?.ToString(),
                                PaymentMode = status["method"]?.ToString(),
                                Result = status["status"]?.ToString() ?? "CANCELLED"
                            };
                            return payments;
                        }


                    }
                    else
                    {
                        var payments = new ChkPayments
                        {
                            TranId = orderid,
                            PaymentId = "",
                            PaymentMode = "",
                            Result = "NOTFOUND"
                        };
                        return payments;
                    }
                }
                return null;
            }
        }
        #endregion


        #region HDFCPAYMENTGATEWAYVERIFICATION
        [HttpGet]
        [Route("HDFCreverify")]
        public async Task<IHttpActionResult> HDFCreverify(string tranId)
        {
            var payments = await FetchHDFCPaymentDetail(tranId);
            if (payments == null || payments.Result == "NOTFOUND")
            {
                return Ok("No pending payments found or payment not found.");
            }

            if (payments.Result != "PENDING")
            {
                await ppc.ProcessPayment(payments);
            }

            if (payments.Result == "FAILED")
            {
                //await HandleFailedPayments(tranId);
                await UpdatePaymentStatus(new List<ChkPayments> { payments });
            }

            return Ok(payments);
        }

        public async Task<ChkPayments> FetchHDFCPaymentDetail(string orderId)
        {
            try
            {
                var url = $"https://smartgateway.hdfcbank.com/orders/{orderId}";
                if (!string.IsNullOrEmpty(G_Obj.hdfcApiKey) && !string.IsNullOrEmpty(G_Obj.hdfcapipwd))
                {
                    var byteArray = Encoding.ASCII.GetBytes($"{G_Obj.hdfcApiKey}:{G_Obj.hdfcapipwd}");
                    _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
                }

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
                var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    var o = JObject.Parse(result);
                    var txnDetail = o["txn_detail"];

                    if (txnDetail != null)
                    {
                        string status = txnDetail["status"]?.ToString();
                        string paymentStatus = "";

                        if (status == "CHARGED")
                        {
                            paymentStatus = "SUCCESS";
                        }
                        else if (status == "NEW")
                        {
                            paymentStatus = "NOT FOUND";
                        }
                        else if (status == "PENDING_VBV")
                        {
                            paymentStatus = "PENDING";
                        }
                        else if (status == "AUTHENTICATION_FAILED")
                        {
                            paymentStatus = "AUTHFAILED";
                        }
                        else if (status == "AUTHORIZATION_FAILED")
                        {
                            paymentStatus = "AUTHRFAILED";
                        }
                        else
                        {
                            paymentStatus = "FAILED";
                        }

                        return new ChkPayments
                        {
                            GenerateBy = "STATUSAPI",
                            TranId = txnDetail["order_id"]?.ToString() ?? orderId,
                            PaymentId = o["payment_gateway_response"]?["epg_txn_id"]?.ToString() ?? string.Empty,
                            PaymentMode = o["payment_method_type"]?.ToString() ?? string.Empty,
                            Result = paymentStatus
                        };
                    }
                }
            }
            catch (Exception Ex)
            {
                return new ChkPayments { TranId = orderId, Result = "ERROR" };
            }

            return new ChkPayments { TranId = orderId, Result = "NOTFOUND" };
        }

        #endregion

        #region CASHFREEPAYMENTGATEWAYVERIFICATION
        [HttpGet]
        [Route("Cashfreereverify")]
        public async Task<IHttpActionResult> Cashfreereverify(string tranId)
        {
            var payments = await FetchCashFreePaymentDetails(tranId);
            if (payments == null || payments.Count == 0)
            {
                return Ok("No pending payments found.");
            }

            var payment = payments.FirstOrDefault();
            if (payment != null && payment.Result != "PENDING")
            {
                await ppc.ProcessPayment(payment);
            }

            if (payment != null && payment.Result == "FAILED")
            {
                //await HandleFailedPayments(tranId);
                await UpdatePaymentStatus(new List<ChkPayments> { payment });
            }

            return Ok(payments.Count);
        }

        public async Task<List<ChkPayments>> FetchCashFreePaymentDetails(string orderId)
        {
            var lstPayments = new List<ChkPayments>();
            try
            {
                
                _httpClient.DefaultRequestHeaders.Add("x-client-id", G_Obj.cashfreeAppId);
                _httpClient.DefaultRequestHeaders.Add("x-client-secret", G_Obj.cashfreesecretKey);
                _httpClient.DefaultRequestHeaders.Add("x-api-version", "2022-09-01");
                _httpClient.DefaultRequestHeaders.Add("accept", "application/json");

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;

                string url = $"https://api.cashfree.com/pg/orders/{orderId}/payments";
                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    JArray jsonArray = JArray.Parse(result);

                    if (jsonArray.Count == 0)
                    {
                        lstPayments.Add(new ChkPayments { TranId = orderId, Result = "NOTFOUND" });
                    }
                    else
                    {
                        foreach (var paymentData in jsonArray)
                        {
                            var payment = new ChkPayments
                            {
                                TranId = paymentData["order_id"]?.ToString() ?? orderId,
                                PaymentId = paymentData["cf_payment_id"]?.ToString(),
                                PaymentMode = paymentData["payment_group"]?.ToString(),
                                Result = paymentData["payment_status"]?.ToString() ?? "CANCELLED"
                            };

                            if (!payment.Result.Contains("PENDING"))
                            {
                                lstPayments.Add(payment);
                            }
                        }
                    }
                }
                else
                {
                    lstPayments.Add(new ChkPayments { TranId = orderId, Result = "NOTFOUND" });
                }
            }
            catch (Exception Ex)
            {
                lstPayments.Add(new ChkPayments { TranId = orderId, Result = "ERROR" });
            }

            if (lstPayments.Count > 0)
            {
                await HandleFailedPayments(orderId);
                //UpdatePaymentStatus(new List<ChkPayments> { lstPayments });
            }

            return lstPayments;
        }
        #endregion


    }

}