using ImageUploadAPI.Authentication;
using Microsoft.Ajax.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Paytm;
using Razorpay.Api;
using Savings.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Results;
using System.Web.UI.WebControls;
using static CommonSavings.Models.Modelclass;



namespace CommonSavings.Controllers
{
    [RoutePrefix("ProcessPayment")]
    public class ProcessPaymentController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        public GlobalMethods G_Obj = new GlobalMethods();
        public SoftControlController sc = new SoftControlController();
        public NotificationController nc = new NotificationController();
        public List<ChkSchemepg> scheme = new List<ChkSchemepg>();
        public string workingKeymnp = System.Configuration.ConfigurationManager.AppSettings["workingKeymnp"].ToString();
        public string workingKeytvk = System.Configuration.ConfigurationManager.AppSettings["workingKeytvk"].ToString();
        public string workingKeytry = System.Configuration.ConfigurationManager.AppSettings["workingKeytry"].ToString();
        public string workingKeydgl = System.Configuration.ConfigurationManager.AppSettings["workingKeydgl"].ToString();
        public string workingKeyptm = System.Configuration.ConfigurationManager.AppSettings["workingKeyptm"].ToString();



        //ProcessPayment/Gettransactiondet?tranid=
        [HttpGet]
        [Route("Gettransactiondet")]
        public IHttpActionResult Gettransactiondet(string tranid)
        {
            if (string.IsNullOrEmpty(tranid))
            {
                return BadRequest("Tranid is required.");
            }
            try
            {
                string strSql = "SELECT TRANID,RESULT,TRANDATE,PAYMENTID,GROUPCODE,REGNO,INSTALLMENT,AMOUNT FROM SCHEMEPG WHERE TRANID='" + tranid + "'";

                DataTable dataTable1 = (DataTable)G_Obj._GetSqlValue(strSql, G_Obj.Cn, null);

                if (dataTable1 == null || dataTable1.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "NO Records Found.");
                }

                var transactionlist = (from DataRow row in dataTable1.Rows
                  select new transactionlist
                  {
                      TRANID = row["TRANID"].ToString(),
                      RESULT = row["RESULT"].ToString(),
                      DATE = row["TRANDATE"].ToString(),
                      PAYMENTID = row["PAYMENTID"].ToString(),
                      GROUPCODE = row["GROUPCODE"].ToString(),
                      REGNO = row["REGNO"].ToString(),
                      INSTALLMENT = row["INSTALLMENT"].ToString(),
                      AMOUNT = row["AMOUNT"].ToString(),
                  }).ToList();
                return Ok(transactionlist);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        public class transactionlist
        {
            public string TRANID { get; set; }
            public string RESULT { get; set; }
            public string GROUPCODE { get; set; }
            public string REGNO { get; set; }
            public string INSTALLMENT { get; set; }
            public string AMOUNT { get; set; }
            public string DATE { get; set; }
            public string PAYMENTID { get; set; }

        }
        class Program
        {
            static void Main()
            {
                string input = "NAJINDIA:ournaj123";

                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(input);
                    byte[] hash = sha256.ComputeHash(bytes);

                    StringBuilder builder = new StringBuilder();
                    foreach (byte b in hash)
                        builder.Append(b.ToString("x2"));

                    Console.WriteLine("SHA256 Hash:");
                    Console.WriteLine(builder.ToString());
                }
            }
        }

        //ProcessPayment/Webhook
        [HttpPost]
        [Route("Webhook")]
        public async Task<IHttpActionResult> Webhook()
        {
            try
            {
                string requestBody = await Request.Content.ReadAsStringAsync();
                string webhookUsername = "NAJINDIA";      // your configured username
                string webhookPassword = "ournaj123";     // your configured password

                string combined = webhookUsername + ":" + webhookPassword;

                string generatedHash;
                using (var sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    byte[] bytes = System.Text.Encoding.UTF8.GetBytes(combined);
                    byte[] hash = sha256.ComputeHash(bytes);
                    generatedHash = BitConverter.ToString(hash).Replace("-", "").ToLower();
                }

                string authHeader = Request.Headers.Contains("Authorization")
                ? Request.Headers.GetValues("Authorization").FirstOrDefault()
                : "NO AUTH HEADER";

                if (authHeader != generatedHash)
                {
                    return Content(System.Net.HttpStatusCode.Unauthorized, "Invalid Signature");
                }

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);

                string tranId = json?.payload?.merchantOrderId?.ToString();
                string state = json?.payload?.state?.ToString();
                string errorCode = json?.payload?.errorCode?.ToString();
                string Reason = json?.payload?.detailedErrorCode?.ToString();

                if (string.IsNullOrEmpty(tranId))
                    return Ok();

                // ===============================
                // ✅ SUCCESS CASE
                // ===============================
                if (state == "COMPLETED")
                {
                    string orderId = json?.payload?.orderId?.ToString();
                    string paymentMode = json?.payload?.paymentDetails?[0]?.paymentMode?.ToString();

                    // 🔹 Create object exactly like Flutter sends
                    ChkPayments chk = new ChkPayments
                    {
                        Result = state,
                        TranId = tranId,
                        PaymentId = orderId,
                        PaymentMode = string.IsNullOrEmpty(paymentMode) ? "APP" : paymentMode,
                        GenerateBy = "",
                        Referenceid = ""
                    };

                    // 🔹 Directly call your existing method
                    await ProcessPayment(chk);
                    string resultValue = !string.IsNullOrEmpty(errorCode)
                                         ? errorCode
                                         : state;
                    string updateFailed = @"
                    UPDATE SCHEMEPG
                    SET RESJSON = @Reason
                    WHERE TRANID = @tranId
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";

                    G_Obj._GetSqlValue(updateFailed, G_Obj.Cn, null,
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));

                    return Ok();  // VERY 
                }

                else
                {
                    string resultValue = !string.IsNullOrEmpty(errorCode)
                                         ? errorCode
                                         : state;

                    string updateFailed = @"
                UPDATE SCHEMEPG
                SET RESULT = @result,RESJSON=@Reason
                WHERE TRANID = @tranId
                AND ISNULL(RESULT,'') <> 'SUCCESS'";

                    G_Obj._GetSqlValue(updateFailed, G_Obj.Cn, null,
                        new SqlParameter("@result", resultValue),
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));
                }

                return Ok(); // VERY IMPORTANT (prevents retries)
            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);
                return Ok(); // Always return OK to avoid retry storm
            }
        }
        private string GenerateSHA256(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();
                foreach (byte b in hash)
                    builder.Append(b.ToString("x2")); // lowercase hex

                return builder.ToString();
            }
        }


        //https://krishnajewellery.net/ProcessPayment/postrazorresponse
        [HttpPost]
        [Route("postrazorresponse")]
        public async Task<IHttpActionResult> PostRazorWebhook()
        {
            var webhookSecret = "krskrishna@123";
            string body = await Request.Content.ReadAsStringAsync();

            string signature = null;

            if (Request.Headers.Contains("X-Razorpay-Signature"))
            {
                var values = Request.Headers.GetValues("X-Razorpay-Signature");
                signature = values?.FirstOrDefault();
            }
            //if (string.IsNullOrEmpty(signature))
            //{
            //    return BadRequest("Missing signature");
            //}
            string generatedSignature;
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(webhookSecret)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
                generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();
            }

            //if (generatedSignature != signature)
            //{
            //    return Unauthorized();
            //}

            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO razorpaywebhook (RawResponse, receivedat) VALUES (@RawResponse, @receivedat)",
                G_Obj.Cn))
            {
                cmd.Parameters.AddWithValue("@RawResponse", body);
                cmd.Parameters.AddWithValue("@receivedat", DateTime.Now);

                if (G_Obj.Cn.State == ConnectionState.Closed)
                    G_Obj.Cn.Open();

                cmd.ExecuteNonQuery();
            }

            return Ok();
        }

        //ProcessPayment/razorpayWebhook
        [HttpPost]
        [Route("razorpayWebhook")]
        public async Task<IHttpActionResult> razorWebhook()
        {
            try
            {
                string requestBody = await Request.Content.ReadAsStringAsync();
                var webhookSecret = "krskrishna@123";
                string body = await Request.Content.ReadAsStringAsync();
                IEnumerable<string> values;
                string signature = null;
                if (Request.Headers.TryGetValues("X-Razorpay-Signature", out values))
                {
                    signature = values.FirstOrDefault();
                }
                if (signature == null)
                {
                    return BadRequest("Missing signature");
                }
                string generatedSignature;
                using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(webhookSecret)))
                {
                    var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(body));
                    generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();
                }
                if (generatedSignature != signature)
                {
                    return Unauthorized();
                }

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);
                // List to hold payments from both JSON types
                List<dynamic> payments = new List<dynamic>();
                //  Payment List JSON with Item List
                if (json.items != null)
                {
                    foreach (var item in json.items)
                    {
                        payments.Add(item);
                    }
                }

                //  Webhook JSON without Items array
                else if (json.payload?.payment?.entity != null)
                {
                    payments.Add(json.payload.payment.entity);
                }

                // If nothing found
                if (payments.Count == 0)
                    return Ok();

                foreach (var item in payments)
                {
                    string tranId = item?.notes?.tran_id?.ToString();
                    string status = item?.status?.ToString();
                    string errorCode = item?.error_code?.ToString();
                    string reason = item?.error_description?.ToString();
                    string paymentId = item?.id?.ToString();
                    string paymentMode = item?.method?.ToString();

                    if (string.IsNullOrEmpty(tranId))
                        continue;

                    // ===============================
                    // SUCCESS
                    // ===============================
                    if (status == "captured" || status == "success")
                    {
                        ChkPayments chk = new ChkPayments
                        {
                            Result = "SUCCESS",
                            TranId = tranId,
                            PaymentId = paymentId,
                            PaymentMode = string.IsNullOrEmpty(paymentMode) ? "APP" : paymentMode,
                            GenerateBy = "",
                            Referenceid = ""
                        };

                        await ProcessPayment(chk);

                        string updateSuccess = @"
                        UPDATE SCHEMEPG
                        SET RESJSON = @Reason
                        WHERE TRANID = @tranId
                        AND ISNULL(RESULT,'') <> 'SUCCESS'";

                        G_Obj._GetSqlValue(updateSuccess, G_Obj.Cn, null,
                            new SqlParameter("@Reason", requestBody),
                            new SqlParameter("@tranId", tranId));
                    }

                    // ===============================
                    // FAILED
                    // ===============================
                    else
                    {
                        string resultValue = !string.IsNullOrEmpty(errorCode)
                                             ? errorCode
                                             : status;

                        string updateFailed = @"
                        UPDATE SCHEMEPG
                        SET RESULT = @result,
                            RESJSON = @Reason
                        WHERE TRANID = @tranId
                        AND ISNULL(RESULT,'') <> 'SUCCESS'";

                        G_Obj._GetSqlValue(updateFailed, G_Obj.Cn, null,
                            new SqlParameter("@result", resultValue),
                            new SqlParameter("@Reason", requestBody),
                            new SqlParameter("@tranId", tranId));
                    }
                }

                return Ok();
            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);
                return Ok(); // Always return OK to avoid retry storm
            }
        }

        //ProcessPayment/cashfreewebhook
        [HttpPost]
        [Route("CASHFREEWEBHOOK")]
        public async Task<IHttpActionResult> CashfreeWebhook()
        {
            //SqlTransaction trandb = null;
            try
            {
                string requestBody = await Request.Content.ReadAsStringAsync();

                G_Obj.LogError(new Exception("Webhook: " + requestBody));

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);
                string orderId = json?.data?.order?.order_id?.ToString();
                string paymentId = json?.data?.payment?.cf_payment_id?.ToString();
                string state = json?.data?.payment?.payment_status?.ToString();
                string paymentMode = json?.data?.payment?.payment_group?.ToString();
                //trandb = G_Obj.Cn.BeginTransaction();
                var tranObj = G_Obj.GetSqlValue(
                    $"SELECT TRANID FROM SCHEMEPG WHERE ORDERID='{orderId}'",
                    G_Obj.Cn, null);
                string tranId = tranObj?.ToString();
                if (string.IsNullOrEmpty(tranId))
                {
                    //trandb.Rollback(); 
                    return Ok("TRANID NOT FOUND");
                }
                if (state == "SUCCESS")
                {
                    ChkPayments chk = new ChkPayments
                    {
                        Result = state,
                        TranId = tranId,
                        PaymentId = paymentId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = ""
                    };

                    await ProcessPayment(chk);

                    G_Obj.LogError(new Exception("SUCCESS processed for " + tranId));
                }
                else
                {

                    SqlTransaction trandb = G_Obj.Cn.BeginTransaction();
                    string updateFailed = @"
                    UPDATE SCHEMEPG
                    SET RESULT = @result,
                        RESJSON = @Reason
                    WHERE TRANID = @tranId
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";
                    G_Obj._GetSqlValue(updateFailed, G_Obj.Cn, trandb,
                        new SqlParameter("@result", state),
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));
                    trandb.Commit();
                    G_Obj.LogError(new Exception("FAILED updated for " + tranId));
                }
                return Ok("UPDATED");
            }
            catch (Exception ex)
            {
                try
                {
                }
                catch { }
                G_Obj.LogError(ex);
                return InternalServerError(ex);
            }
        }
        //ProcessPayment/HDFCWEBHOOK
        // Trichy HDFC
        [HttpPost]
        [Route("HDFCWEBHOOK")]
        public async Task<IHttpActionResult> HdfcWebhook()
        {
            //SqlTransaction trandb = null;
            try
            {

                const string username = "akttrywebhook";
                const string password = "akttry@123";

                string requestBody = await Request.Content.ReadAsStringAsync();

                var authHeader = Request.Headers.Authorization;

                if (authHeader == null || authHeader.Scheme != "Basic")
                {
                    return Unauthorized();
                }

                // Decode Base64(username:password)
                string credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(authHeader.Parameter));

                string[] parts = credentials.Split(':');

                if (parts.Length != 2 ||
                    parts[0] != username ||
                    parts[1] != password)
                {
                    return Unauthorized();
                }

                G_Obj.LogError(new Exception("Webhook: " + requestBody));

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);

                string orderId = json["content"]?["order"]?["order_id"]?.ToString();
                string paymentId = json["id"]?.ToString(); // Event ID
                string state = json["content"]?["order"]?["status"]?.ToString();
                string paymentMode = json["content"]?["order"]?["payment_method"]?.ToString();
                //string txnId = json["content"]?["order"]?["txn_id"]?.ToString();
                //trandb = G_Obj.Cn.BeginTransaction();

                _stringBuilder.Clear();
                _stringBuilder.Append($"SELECT TRANID FROM SCHEMEPG WHERE TRANID='{orderId}'");
                var result = G_Obj.GetSqlValue(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran).ToString();
                string tranId = result?.ToString();
                if (string.IsNullOrEmpty(tranId))
                {
                    //trandb.Rollback(); 
                    return Ok("TRANID NOT FOUND");
                }
                if (state == "CHARGED")
                {
                    ChkPayments chk = new ChkPayments
                    {
                        Result = "SUCCESS",
                        TranId = tranId,
                        PaymentId = paymentId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = ""
                    };

                    await ProcessPayment(chk);

                    G_Obj.LogError(new Exception("SUCCESS processed for " + tranId));
                }
                else
                {
                    SqlTransaction trandb = G_Obj.Cn.BeginTransaction();

                    string updateFailed = @"
                        UPDATE SCHEMEPG
                        SET RESULT = @result,
                        RESJSON = @Reason,PGTYPE='HDFC'
                        WHERE TRANID = @tranId
                          AND ISNULL(RESULT,'') <> 'SUCCESS'";

                    G_Obj._GetSqlValue(
                        updateFailed,
                        G_Obj.Cn,
                        trandb,
                        new SqlParameter("@result", state),
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));

                    trandb.Commit();

                    G_Obj.LogError(new Exception(state + " updated for " + tranId));
                }
                return Ok("UPDATED");
            }
            catch (Exception ex)
            {
                try
                {
                }
                catch { }
                G_Obj.LogError(ex);
                return InternalServerError(ex);
            }
        }

        // Dindugal HDFC
        //ProcessPayment/DINHDFCWEBHOOK
        [HttpPost]
        [Route("DINHDFCWEBHOOK")]
        public async Task<IHttpActionResult> DinHdfcWebhook()
        {
            //SqlTransaction trandb = null;
            try
            {

                const string username = "akttrywebhook";
                const string password = "akttry@123";

                string requestBody = await Request.Content.ReadAsStringAsync();

                var authHeader = Request.Headers.Authorization;

                if (authHeader == null || authHeader.Scheme != "Basic")
                {
                    return Unauthorized();
                }

                // Decode Base64(username:password)
                string credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(authHeader.Parameter));

                string[] parts = credentials.Split(':');

                if (parts.Length != 2 ||
                    parts[0] != username ||
                    parts[1] != password)
                {
                    return Unauthorized();
                }

                G_Obj.LogError(new Exception("Webhook: " + requestBody));

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);


                string orderId = json["content"]?["order"]?["order_id"]?.ToString();
                string paymentId = json["id"]?.ToString(); // Event ID
                string state = json["content"]?["order"]?["status"]?.ToString();
                string paymentMode = json["content"]?["order"]?["payment_method"]?.ToString();
                //trandb = G_Obj.Cn.BeginTransaction();

                _stringBuilder.Clear();
                _stringBuilder.Append($"SELECT TRANID FROM SCHEMEPG WHERE TRANID='{orderId}'");
                var result = G_Obj.GetSqlValue(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran).ToString();
                string tranId = result?.ToString();
                if (string.IsNullOrEmpty(tranId))
                {
                    //trandb.Rollback(); 
                    return Ok("TRANID NOT FOUND");
                }
                if (state == "CHARGED")
                {
                    ChkPayments chk = new ChkPayments
                    {
                        Result = "SUCCESS",
                        TranId = tranId,
                        PaymentId = paymentId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = ""
                    };
                    var response = await ProcessPayment(chk);

                    G_Obj.LogError(new Exception(
                        JsonConvert.SerializeObject(response)));
                }
                else
                {
                    SqlTransaction trandb = G_Obj.Cn.BeginTransaction();

                    string updateFailed = @"
                        UPDATE SCHEMEPG
                        SET RESULT = @result,
                        RESJSON = @Reason
                        WHERE TRANID = @tranId
                          AND ISNULL(RESULT,'') <> 'SUCCESS'";

                    G_Obj._GetSqlValue(
                        updateFailed,
                        G_Obj.Cn,
                        trandb,
                        new SqlParameter("@result", state),
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));

                    trandb.Commit();

                    G_Obj.LogError(new Exception(state + " updated for " + tranId));
                }
                return Ok("UPDATED");
            }
            catch (Exception ex)
            {
                try
                {
                }
                catch { }
                G_Obj.LogError(ex);
                return InternalServerError(ex);
            }
        }
        // Thuvarankurichi HDFC
        //ProcessPayment/THUHDFCWEBHOOK
        [HttpPost]
        [Route("THUHDFCWEBHOOK")]
        public async Task<IHttpActionResult> ThuHdfcWebhook()
        {
            //SqlTransaction trandb = null;
            try
            {

                const string username = "akttrywebhook";
                const string password = "akttry@123";

                string requestBody = await Request.Content.ReadAsStringAsync();

                var authHeader = Request.Headers.Authorization;

                if (authHeader == null || authHeader.Scheme != "Basic")
                {
                    return Unauthorized();
                }

                // Decode Base64(username:password)
                string credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(authHeader.Parameter));

                string[] parts = credentials.Split(':');

                if (parts.Length != 2 ||
                    parts[0] != username ||
                    parts[1] != password)
                {
                    return Unauthorized();
                }

                G_Obj.LogError(new Exception("Webhook: " + requestBody));

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);


                string orderId = json["content"]?["order"]?["order_id"]?.ToString();
                string paymentId = json["id"]?.ToString(); // Event ID
                string state = json["content"]?["order"]?["status"]?.ToString();
                string paymentMode = json["content"]?["order"]?["payment_method"]?.ToString();
                //trandb = G_Obj.Cn.BeginTransaction();

                _stringBuilder.Clear();
                _stringBuilder.Append($"SELECT TRANID FROM SCHEMEPG WHERE TRANID='{orderId}'");
                var result = G_Obj.GetSqlValue(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran).ToString();
                string tranId = result?.ToString();
                if (string.IsNullOrEmpty(tranId))
                {
                    //trandb.Rollback(); 
                    return Ok("TRANID NOT FOUND");
                }
                if (state == "CHARGED")
                {
                    ChkPayments chk = new ChkPayments
                    {
                        Result = "SUCCESS",
                        TranId = tranId,
                        PaymentId = paymentId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = ""
                    };

                    await ProcessPayment(chk);

                    G_Obj.LogError(new Exception("SUCCESS processed for " + tranId));
                }
                else
                {
                    SqlTransaction trandb = G_Obj.Cn.BeginTransaction();

                    string updateFailed = @"
                        UPDATE SCHEMEPG
                        SET RESULT = @result,
                        RESJSON = @Reason
                        WHERE TRANID = @tranId
                          AND ISNULL(RESULT,'') <> 'SUCCESS'";

                    G_Obj._GetSqlValue(
                        updateFailed,
                        G_Obj.Cn,
                        trandb,
                        new SqlParameter("@result", state),
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));

                    trandb.Commit();

                    G_Obj.LogError(new Exception(state + " updated for " + tranId));
                }
                return Ok("UPDATED");
            }
            catch (Exception ex)
            {
                try
                {
                }
                catch { }
                G_Obj.LogError(ex);
                return InternalServerError(ex);
            }
        }

        // Manaparai HDFC
        //ProcessPayment/MNPHDFCWEBHOOK
        [HttpPost]
        [Route("MNPHDFCWEBHOOK")]
        public async Task<IHttpActionResult> MnpHdfcWebhook()
        {
            //SqlTransaction trandb = null;
            try
            {

                const string username = "akttrywebhook";
                const string password = "akttry@123";

                string requestBody = await Request.Content.ReadAsStringAsync();

                var authHeader = Request.Headers.Authorization;

                if (authHeader == null || authHeader.Scheme != "Basic")
                {
                    return Unauthorized();
                }

                // Decode Base64(username:password)
                string credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(authHeader.Parameter));

                string[] parts = credentials.Split(':');

                if (parts.Length != 2 ||
                    parts[0] != username ||
                    parts[1] != password)
                {
                    return Unauthorized();
                }

                G_Obj.LogError(new Exception("Webhook: " + requestBody));

                dynamic json = Newtonsoft.Json.JsonConvert.DeserializeObject(requestBody);


                string orderId = json["content"]?["order"]?["order_id"]?.ToString();
                string paymentId = json["id"]?.ToString(); // Event ID
                string state = json["content"]?["order"]?["status"]?.ToString();
                string paymentMode = json["content"]?["order"]?["payment_method"]?.ToString();
                //trandb = G_Obj.Cn.BeginTransaction();

                _stringBuilder.Clear();
                _stringBuilder.Append($"SELECT TRANID FROM SCHEMEPG WHERE TRANID='{orderId}'");
                var result = G_Obj.GetSqlValue(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran).ToString();
                string tranId = result?.ToString();
                if (string.IsNullOrEmpty(tranId))
                {
                    //trandb.Rollback(); 
                    return Ok("TRANID NOT FOUND");
                }
                if (state == "CHARGED")
                {
                    ChkPayments chk = new ChkPayments
                    {
                        Result = "SUCCESS",
                        TranId = tranId,
                        PaymentId = paymentId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = ""
                    };

                    await ProcessPayment(chk);

                    G_Obj.LogError(new Exception("SUCCESS processed for " + tranId));
                }
                else
                {
                    SqlTransaction trandb = G_Obj.Cn.BeginTransaction();

                    string updateFailed = @"
                        UPDATE SCHEMEPG
                        SET RESULT = @result,
                        RESJSON = @Reason
                        WHERE TRANID = @tranId
                          AND ISNULL(RESULT,'') <> 'SUCCESS'";

                    G_Obj._GetSqlValue(
                        updateFailed,
                        G_Obj.Cn,
                        trandb,
                        new SqlParameter("@result", state),
                        new SqlParameter("@Reason", requestBody),
                        new SqlParameter("@tranId", tranId));

                    trandb.Commit();

                    G_Obj.LogError(new Exception(state + " updated for " + tranId));
                }
                return Ok("UPDATED");
            }
            catch (Exception ex)
            {
                try
                {
                }
                catch { }
                G_Obj.LogError(ex);
                return InternalServerError(ex);
            }
        }
        public static byte[] HexToBytes(string hex)
        {
            if (hex.Length % 2 != 0)
                throw new ArgumentException("Invalid hex string length");

            byte[] bytes = new byte[hex.Length / 2];

            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
            }

            return bytes;
        }
        public static string Decrypt(string encResp,
                            string workingKey)
        {
            byte[] key =
                MD5.Create()
                .ComputeHash(
                Encoding.UTF8.GetBytes(
                workingKey));

            byte[] iv =
            {
        0,1,2,3,4,5,6,7,
        8,9,10,11,12,13,14,15
    };

            byte[] cipherBytes =
                HexToBytes(encResp);

            using (RijndaelManaged rij =
                new RijndaelManaged())
            {
                rij.Key = key;
                rij.IV = iv;

                ICryptoTransform decryptor =
                    rij.CreateDecryptor(
                    rij.Key,
                    rij.IV);

                using (MemoryStream ms =
                    new MemoryStream(cipherBytes))
                using (CryptoStream cs =
                    new CryptoStream(
                    ms,
                    decryptor,
                    CryptoStreamMode.Read))
                using (StreamReader sr =
                    new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }
        private string GetValue(
   Dictionary<string, string> dict,
   string key)
        {
            string value;

            if (dict.TryGetValue(key, out value))
                return value;

            return "";

        }

        [HttpPost]
        [Route("ccavenueresponsemnp")]
        public async Task<IHttpActionResult> CCAvenueResponsemnp()
        {

            try
            {
                string encResp = null;

                if (Request.Content.IsMimeMultipartContent())
                {
                    var provider = await Request.Content.ReadAsMultipartAsync();
                    var encRespContent = provider.Contents
                        .FirstOrDefault(x =>
                            x.Headers.ContentDisposition.Name?.Trim('"') == "encResp");

                    if (encRespContent != null)
                    {
                        encResp = await encRespContent.ReadAsStringAsync();
                    }
                }
                else
                {
                    var formData = await Request.Content.ReadAsFormDataAsync();
                    encResp = formData["encResp"];
                }

                if (string.IsNullOrEmpty(encResp))
                {
                    var queryParams = Request.GetQueryNameValuePairs();
                    encResp = queryParams.FirstOrDefault(q => q.Key == "encResp").Value;
                }

                if (string.IsNullOrEmpty(encResp))
                    return Ok();


 

                string decrypted = Decrypt(encResp, workingKeymnp);


                var dict = decrypted
                            .Split('&')
                            .Select(x => x.Split(new[] { '=' }, 2))
                            .ToDictionary(
                            x => x[0],
                            x => x.Length > 1 ? x[1] : "");


                string orderId = GetValue(dict, "order_id");
                string status = GetValue(dict, "order_status");
                string trackingId = GetValue(dict, "tracking_id");
                string paymentMode = GetValue(dict, "payment_mode");
                string bankRefNo = GetValue(dict, "bank_ref_no");


                //==============================
                // SUCCESS CASE
                //==============================

                if (status.Equals("Success",
                    StringComparison.OrdinalIgnoreCase))
                {

                    ChkPayments chk = new ChkPayments()
                    {
                        Result = "SUCCESS",
                        TranId = orderId,
                        PaymentId = trackingId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = bankRefNo
                    };


                    await ProcessPayment(chk);


                    string updateQuery = @"
                    UPDATE SCHEMEPG
                    SET RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                    WHERE TRANID=@TRANID
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";


                    G_Obj._GetSqlValue(updateQuery,
                        G_Obj.Cn,
                        null,
                        new SqlParameter("@RESJSON", decrypted),
                        new SqlParameter("@TRANID", orderId));


                    return Ok();

                }


                //==============================
                // FAILED CASE
                //==============================


                string failedQuery = @"
                UPDATE SCHEMEPG
                SET RESULT=@RESULT,
                    RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                WHERE TRANID=@TRANID
                AND ISNULL(RESULT,'') <> 'SUCCESS'";


                G_Obj._GetSqlValue(failedQuery,
                    G_Obj.Cn,
                    null,
                    new SqlParameter("@RESULT", status),
                    new SqlParameter("@RESJSON", decrypted),
                    new SqlParameter("@TRANID", orderId));


                return Ok();

            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);

                //Avoid retries
                return Ok();
            
             

            }
           
        }
        [HttpPost]
        [Route("ccavenueresponsetvk")]
        public async Task<IHttpActionResult> CCAvenueResponsetvk()
        {

            try
            {
                string encResp = null;

                if (Request.Content.IsMimeMultipartContent())
                {
                    var provider = await Request.Content.ReadAsMultipartAsync();
                    var encRespContent = provider.Contents
                        .FirstOrDefault(x =>
                            x.Headers.ContentDisposition.Name?.Trim('"') == "encResp");

                    if (encRespContent != null)
                    {
                        encResp = await encRespContent.ReadAsStringAsync();
                    }
                }
                else
                {
                    var formData = await Request.Content.ReadAsFormDataAsync();
                    encResp = formData["encResp"];
                }

                if (string.IsNullOrEmpty(encResp))
                {
                    var queryParams = Request.GetQueryNameValuePairs();
                    encResp = queryParams.FirstOrDefault(q => q.Key == "encResp").Value;
                }

                if (string.IsNullOrEmpty(encResp))
                    return Ok();




                string decrypted = Decrypt(encResp, workingKeytvk);


                var dict = decrypted
                            .Split('&')
                            .Select(x => x.Split(new[] { '=' }, 2))
                            .ToDictionary(
                            x => x[0],
                            x => x.Length > 1 ? x[1] : "");


                string orderId = GetValue(dict, "order_id");
                string status = GetValue(dict, "order_status");
                string trackingId = GetValue(dict, "tracking_id");
                string paymentMode = GetValue(dict, "payment_mode");
                string bankRefNo = GetValue(dict, "bank_ref_no");


                //==============================
                // SUCCESS CASE
                //==============================

                if (status.Equals("Success",
                    StringComparison.OrdinalIgnoreCase))
                {

                    ChkPayments chk = new ChkPayments()
                    {
                        Result = "SUCCESS",
                        TranId = orderId,
                        PaymentId = trackingId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = bankRefNo
                    };


                    await ProcessPayment(chk);


                    string updateQuery = @"
                    UPDATE SCHEMEPG
                    SET RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                    WHERE TRANID=@TRANID
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";


                    G_Obj._GetSqlValue(updateQuery,
                        G_Obj.Cn,
                        null,
                        new SqlParameter("@RESJSON", decrypted),
                        new SqlParameter("@TRANID", orderId));


                    return Ok();

                }


                //==============================
                // FAILED CASE
                //==============================


                string failedQuery = @"
                UPDATE SCHEMEPG
                SET RESULT=@RESULT,
                    RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                WHERE TRANID=@TRANID
                AND ISNULL(RESULT,'') <> 'SUCCESS'";


                G_Obj._GetSqlValue(failedQuery,
                    G_Obj.Cn,
                    null,
                    new SqlParameter("@RESULT", status),
                    new SqlParameter("@RESJSON", decrypted),
                    new SqlParameter("@TRANID", orderId));


                return Ok();

            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);

                //Avoid retries
                return Ok();



            }

        }
        [HttpPost]
        [Route("ccavenueresponsetry")]
        public async Task<IHttpActionResult> CCAvenueResponsetry()
        {

            try
            {
                string encResp = null;

                if (Request.Content.IsMimeMultipartContent())
                {
                    var provider = await Request.Content.ReadAsMultipartAsync();
                    var encRespContent = provider.Contents
                        .FirstOrDefault(x =>
                            x.Headers.ContentDisposition.Name?.Trim('"') == "encResp");

                    if (encRespContent != null)
                    {
                        encResp = await encRespContent.ReadAsStringAsync();
                    }
                }
                else
                {
                    var formData = await Request.Content.ReadAsFormDataAsync();
                    encResp = formData["encResp"];
                }

                if (string.IsNullOrEmpty(encResp))
                {
                    var queryParams = Request.GetQueryNameValuePairs();
                    encResp = queryParams.FirstOrDefault(q => q.Key == "encResp").Value;
                }

                if (string.IsNullOrEmpty(encResp))
                    return Ok();




                string decrypted = Decrypt(encResp, workingKeytry);


                var dict = decrypted
                            .Split('&')
                            .Select(x => x.Split(new[] { '=' }, 2))
                            .ToDictionary(
                            x => x[0],
                            x => x.Length > 1 ? x[1] : "");


                string orderId = GetValue(dict, "order_id");
                string status = GetValue(dict, "order_status");
                string trackingId = GetValue(dict, "tracking_id");
                string paymentMode = GetValue(dict, "payment_mode");
                string bankRefNo = GetValue(dict, "bank_ref_no");


                //==============================
                // SUCCESS CASE
                //==============================

                if (status.Equals("Success",
                    StringComparison.OrdinalIgnoreCase))
                {

                    ChkPayments chk = new ChkPayments()
                    {
                        Result = "SUCCESS",
                        TranId = orderId,
                        PaymentId = trackingId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = bankRefNo
                    };


                    await ProcessPayment(chk);


                    string updateQuery = @"
                    UPDATE SCHEMEPG
                    SET RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                    WHERE TRANID=@TRANID
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";


                    G_Obj._GetSqlValue(updateQuery,
                        G_Obj.Cn,
                        null,
                        new SqlParameter("@RESJSON", decrypted),
                        new SqlParameter("@TRANID", orderId));


                    return Ok();

                }


                //==============================
                // FAILED CASE
                //==============================


                string failedQuery = @"
                UPDATE SCHEMEPG
                SET RESULT=@RESULT,
                    RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                WHERE TRANID=@TRANID
                AND ISNULL(RESULT,'') <> 'SUCCESS'";


                G_Obj._GetSqlValue(failedQuery,
                    G_Obj.Cn,
                    null,
                    new SqlParameter("@RESULT", status),
                    new SqlParameter("@RESJSON", decrypted),
                    new SqlParameter("@TRANID", orderId));


                return Ok();

            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);

                //Avoid retries
                return Ok();



            }

        }
        [HttpPost]
        [Route("ccavenueresponsedgl")]
        public async Task<IHttpActionResult> CCAvenueResponsedgl()
        {

            try
            {
                string encResp = null;

                if (Request.Content.IsMimeMultipartContent())
                {
                    var provider = await Request.Content.ReadAsMultipartAsync();
                    var encRespContent = provider.Contents
                        .FirstOrDefault(x =>
                            x.Headers.ContentDisposition.Name?.Trim('"') == "encResp");

                    if (encRespContent != null)
                    {
                        encResp = await encRespContent.ReadAsStringAsync();
                    }
                }
                else
                {
                    var formData = await Request.Content.ReadAsFormDataAsync();
                    encResp = formData["encResp"];
                }

                if (string.IsNullOrEmpty(encResp))
                {
                    var queryParams = Request.GetQueryNameValuePairs();
                    encResp = queryParams.FirstOrDefault(q => q.Key == "encResp").Value;
                }

                if (string.IsNullOrEmpty(encResp))
                    return Ok();




                string decrypted = Decrypt(encResp, workingKeydgl);


                var dict = decrypted
                            .Split('&')
                            .Select(x => x.Split(new[] { '=' }, 2))
                            .ToDictionary(
                            x => x[0],
                            x => x.Length > 1 ? x[1] : "");


                string orderId = GetValue(dict, "order_id");
                string status = GetValue(dict, "order_status");
                string trackingId = GetValue(dict, "tracking_id");
                string paymentMode = GetValue(dict, "payment_mode");
                string bankRefNo = GetValue(dict, "bank_ref_no");


                //==============================
                // SUCCESS CASE
                //==============================

                if (status.Equals("Success",
                    StringComparison.OrdinalIgnoreCase))
                {

                    ChkPayments chk = new ChkPayments()
                    {
                        Result = "SUCCESS",
                        TranId = orderId,
                        PaymentId = trackingId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = bankRefNo
                    };


                    await ProcessPayment(chk);


                    string updateQuery = @"
                    UPDATE SCHEMEPG
                    SET RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                    WHERE TRANID=@TRANID
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";


                    G_Obj._GetSqlValue(updateQuery,
                        G_Obj.Cn,
                        null,
                        new SqlParameter("@RESJSON", decrypted),
                        new SqlParameter("@TRANID", orderId));


                    return Ok();

                }


                //==============================
                // FAILED CASE
                //==============================


                string failedQuery = @"
                UPDATE SCHEMEPG
                SET RESULT=@RESULT,
                    RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                WHERE TRANID=@TRANID
                AND ISNULL(RESULT,'') <> 'SUCCESS'";


                G_Obj._GetSqlValue(failedQuery,
                    G_Obj.Cn,
                    null,
                    new SqlParameter("@RESULT", status),
                    new SqlParameter("@RESJSON", decrypted),
                    new SqlParameter("@TRANID", orderId));


                return Ok();

            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);

                //Avoid retries
                return Ok();



            }

        }
        [HttpPost]
        [Route("ccavenueresponseptm")]
        public async Task<IHttpActionResult> CCAvenueResponseptm()
        {

            try
            {
                string encResp = null;

                if (Request.Content.IsMimeMultipartContent())
                {
                    var provider = await Request.Content.ReadAsMultipartAsync();
                    var encRespContent = provider.Contents
                        .FirstOrDefault(x =>
                            x.Headers.ContentDisposition.Name?.Trim('"') == "encResp");

                    if (encRespContent != null)
                    {
                        encResp = await encRespContent.ReadAsStringAsync();
                    }
                }
                else
                {
                    var formData = await Request.Content.ReadAsFormDataAsync();
                    encResp = formData["encResp"];
                }

                if (string.IsNullOrEmpty(encResp))
                {
                    var queryParams = Request.GetQueryNameValuePairs();
                    encResp = queryParams.FirstOrDefault(q => q.Key == "encResp").Value;
                }

                if (string.IsNullOrEmpty(encResp))
                    return Ok();




                string decrypted = Decrypt(encResp, workingKeyptm);


                var dict = decrypted
                            .Split('&')
                            .Select(x => x.Split(new[] { '=' }, 2))
                            .ToDictionary(
                            x => x[0],
                            x => x.Length > 1 ? x[1] : "");


                string orderId = GetValue(dict, "order_id");
                string status = GetValue(dict, "order_status");
                string trackingId = GetValue(dict, "tracking_id");
                string paymentMode = GetValue(dict, "payment_mode");
                string bankRefNo = GetValue(dict, "bank_ref_no");


                //==============================
                // SUCCESS CASE
                //==============================

                if (status.Equals("Success",
                    StringComparison.OrdinalIgnoreCase))
                {

                    ChkPayments chk = new ChkPayments()
                    {
                        Result = "SUCCESS",
                        TranId = orderId,
                        PaymentId = trackingId,
                        PaymentMode = paymentMode,
                        GenerateBy = "",
                        Referenceid = bankRefNo
                    };


                    await ProcessPayment(chk);


                    string updateQuery = @"
                    UPDATE SCHEMEPG
                    SET RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                    WHERE TRANID=@TRANID
                    AND ISNULL(RESULT,'') <> 'SUCCESS'";


                    G_Obj._GetSqlValue(updateQuery,
                        G_Obj.Cn,
                        null,
                        new SqlParameter("@RESJSON", decrypted),
                        new SqlParameter("@TRANID", orderId));


                    return Ok();

                }


                //==============================
                // FAILED CASE
                //==============================


                string failedQuery = @"
                UPDATE SCHEMEPG
                SET RESULT=@RESULT,
                    RESJSON=@RESJSON,PGURL='WEBHOOKUPDATION'
                WHERE TRANID=@TRANID
                AND ISNULL(RESULT,'') <> 'SUCCESS'";


                G_Obj._GetSqlValue(failedQuery,
                    G_Obj.Cn,
                    null,
                    new SqlParameter("@RESULT", status),
                    new SqlParameter("@RESJSON", decrypted),
                    new SqlParameter("@TRANID", orderId));


                return Ok();

            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);

                //Avoid retries
                return Ok();



            }

        }
        //ProcessPayment/posthdfcwebhook
        [HttpPost]
        [Route("posthdfcwebhook")]
        public async Task<IHttpActionResult> PostHdfcWebhook()
        {

            try
            {
                const string username = "akttrywebhook";
                const string password = "akttry@123";

                string body = await Request.Content.ReadAsStringAsync();

                // Read Authorization header
                var authHeader = Request.Headers.Authorization;

                if (authHeader == null || authHeader.Scheme != "Basic")
                {
                    return Unauthorized();
                }

                // Decode Base64(username:password)
                string credentials = Encoding.UTF8.GetString(
                    Convert.FromBase64String(authHeader.Parameter));

                string[] parts = credentials.Split(':');

                if (parts.Length != 2 ||
                    parts[0] != username ||
                    parts[1] != password)
                {
                    return Unauthorized();
                }

                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO hdfcwebhook (RawResponse, receivedat) VALUES (@RawResponse, @receivedat)",
                    G_Obj.Cn))
                {
                    cmd.Parameters.AddWithValue("@RawResponse", body);
                    cmd.Parameters.AddWithValue("@receivedat", DateTime.Now);

                    if (G_Obj.Cn.State == ConnectionState.Closed)
                        G_Obj.Cn.Open();

                    cmd.ExecuteNonQuery();
                }

                return Ok();
            }
            catch (Exception ex)
            {
                G_Obj.LogError(new Exception(ex.ToString()));
                throw;
            }
        }

        
        [HttpPost]
        [Route("ProcessPayment")]
        public async Task<IEnumerable<ChkSchemepg>> ProcessPayment([FromBody] ChkPayments chk)
        {
            if (chk == null || string.IsNullOrEmpty(chk.TranId) || string.IsNullOrEmpty(chk.PaymentId))
            {
                return Enumerable.Empty<ChkSchemepg>(); 
            }

            try
            {
                var scheme = await GetSchemeData(chk.TranId, chk.Referenceid);

                if (scheme == null || scheme.Count == 0)
                {
                    return Enumerable.Empty<ChkSchemepg>();
                }

                var schemeItem = scheme[0];
                schemeItem.PAYMENTID = chk.PaymentId.ToString();

                string gc = schemeItem.GROUPCODE;
                string regno = schemeItem.REGNO.ToString();
                decimal amt = schemeItem.AMOUNT;
                SqlTransaction tran = G_Obj.Cn.BeginTransaction();
                try
                {
                    if (schemeItem.INSTALLMENT > 1)
                    {
                        await Processmonthentry(scheme, chk, tran);
                    }
                    else if (schemeItem.INSTALLMENT == 1)
                    {
                        await processnewjoin(scheme, chk, tran);
                        gc = G_Obj.GetSqlValue($"SELECT GROUPCODE FROM SCHEMEPG WHERE TRANID='{schemeItem.TRANID}'", G_Obj.Cn, tran).ToString();
                        regno = G_Obj.GetSqlValue($"SELECT REGNO FROM SCHEMEPG WHERE TRANID='{schemeItem.TRANID}'", G_Obj.Cn, tran).ToString();
                        amt = Convert.ToDecimal(G_Obj.GetSqlValue($"SELECT AMOUNT FROM SCHEMEPG WHERE TRANID='{schemeItem.TRANID}'", G_Obj.Cn, tran).ToString());
                    }

                    tran.Commit();
                    //await nc.NotificationTrigger(gc, regno, amt, schemeItem.INSTALLMENT > 1 ? "NOTIFICATION_MONTHENTRY" : "NOTIFICATION_NEWMEMBER");
                    return BindSuccessdetails(chk.TranId, chk.Referenceid);

                }
                catch (Exception Ex)
                {
                    tran.Rollback();
                    return new List<ChkSchemepg> { new ChkSchemepg { RESULT = $"Transaction error: {Ex.Message}" } };
                }
            }
            catch (Exception Ex)
            {
                return new List<ChkSchemepg> { new ChkSchemepg { RESULT = $"Unexpected error: {Ex.Message}" } };
            }
        }

        public async Task<List<ChkSchemepg>> GetSchemeData(string tranId, string refernceid)
        {
            var tran = G_Obj.Cn.BeginTransaction();
            if (G_Obj.Cn.State == ConnectionState.Closed)
            {
                G_Obj.Cn.Open();
            }

            _stringBuilder.Clear();
            _stringBuilder.Append("SELECT DISTINCT TOP 1 B.PNAME,B.PERSONALID,B.DOORNO ,B.ADDRESS1 ,B.ADDRESS2,B.AREA,B.CITY ,(CASE WHEN ISNULL(B.STATE,'')= '' THEN 'TN' ELSE ISNULL(B.STATE,'') END)STATE");
            _stringBuilder.AppendLine(",(CASE WHEN ISNULL(B.COUNTRY,'')= '' THEN 'India' ELSE ISNULL(B.COUNTRY,'') END)COUNTRY ,B.PINCODE,B.MOBILE,(CASE WHEN ISNULL(B.EMAIL,'')= ''");
            _stringBuilder.AppendLine("THEN 'test@gmail.com' ELSE ISNULL(B.EMAIL,'')END)EMAIL,A.SCHEMEID,A.COSTID  ,B.UPDATETIME,A.WEIGHT,A.RATE,A.INSTALLMENT,A.AMOUNT,A.UMOBILENO,A.TRANID,A.GROUPCODE,A.REGNO,A.COMPANYID,A.SYSTEMID,B.NOMENI,B.ANNIVERSARY_DATE,'' PAYMENTID");
            //if (!string.IsNullOrEmpty(refernceid))
                _stringBuilder.AppendLine(" FROM SCHEMEPG AS A INNER JOIN PERSONALINFO AS B ON A.UMOBILENO = B.MOBILE AND A.TRANID=B.PERSONALID ");
            //else
            //    _stringBuilder.AppendLine(" FROM SCHEMEPG AS A INNER JOIN PERSONALINFO AS B ON A.TRANID = B.PERSONALID ");

            if (!string.IsNullOrEmpty(tranId) && tranId.StartsWith("order") && !string.IsNullOrEmpty(refernceid))
                _stringBuilder.AppendLine($" WHERE B.PERSONALID='{refernceid}' AND A.ORDERID='{tranId}' AND ISNULL(RECEIPTNO,'')=''");
            else if (!string.IsNullOrEmpty(tranId) && !string.IsNullOrEmpty(refernceid))
                _stringBuilder.AppendLine($" WHERE B.PERSONALID='{refernceid}' AND A.TRANID='{tranId}' AND ISNULL(RECEIPTNO,'')='' AND ISNULL(RECEIPTNO,'')='' ");
            else
            _stringBuilder.AppendLine($" WHERE  A.TRANID='{tranId}' AND ISNULL(RECEIPTNO,'')='' ORDER BY B.UPDATETIME DESC");
            //else
            //    _stringBuilder.AppendLine($" WHERE A.TRANID='{tranId}' AND ISNULL(RECEIPTNO,'')=''");
            //DataTable dtPay = new DataTable();
            //dtPay = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
            //return scheme = G_Obj.ConvertDataTable<ChkSchemepg>(dtPay);

            DataTable dt = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, tran);
            tran.Commit();
            return G_Obj.ConvertDataTable<ChkSchemepg>(dt);
        }



        public async Task Processmonthentry(List<ChkSchemepg> scheme, ChkPayments chk, SqlTransaction tran)
        {
            try
            {
                string remarks = string.IsNullOrEmpty(chk.GenerateBy) ? "" : chk.GenerateBy.ToString();
                foreach (var _scheme in scheme)
                {
                    string sql = "INSERTSCHEMETRAN";
                    var parameters = new SqlParameter[]
                     {
                         new SqlParameter("@COSTID", _scheme.COMPANYID),
                         new SqlParameter("@GROUPCODE", _scheme.GROUPCODE),
                         new SqlParameter("@REGNO", _scheme.REGNO),
                         new SqlParameter("@AMOUNT", _scheme.AMOUNT),
                         new SqlParameter("@WEIGHT", _scheme.WEIGHT),
                         new SqlParameter("@SWEIGHT", "0"),
                         new SqlParameter("@GRSWT", _scheme.WEIGHT),
                         new SqlParameter("@RATE", _scheme.RATE),
                         new SqlParameter("@SRATE", ""),
                         new SqlParameter("@ACCODE", ""),
                         new SqlParameter("@MODEPAY", "R"),
                         new SqlParameter("@INSTALLMENT", _scheme.INSTALLMENT),
                         new SqlParameter("@REMARKS", remarks),
                         new SqlParameter("@TRANID", _scheme.TRANID),
                         new SqlParameter("@PAYMENTID", chk.PaymentId),
                         new SqlParameter("@SYSTEMID", _scheme.SYSTEMID)
                     };


                    G_Obj.GetSP_ExecSqlQry(sql, G_Obj.Cn, parameters, tran);
                    _stringBuilder.Clear();
                    _stringBuilder.AppendLine($"UPDATE SCHEMEPG SET MODEOFPAY = '{chk.PaymentMode.ToUpper()}', GENERATE = '{remarks.ToUpper()}'");
                    if (!string.IsNullOrEmpty(chk.TranId) && chk.TranId.StartsWith("order"))
                        _stringBuilder.AppendLine($" WHERE ORDERID = '{chk.TranId}'");
                    else
                        _stringBuilder.AppendLine($"WHERE TRANID = '{chk.TranId}'");
                    G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, tran);
                }
            }
            catch (Exception Ex)
            {
                if (tran != null)
                {
                    tran.Rollback();
                }
            }
        }


        public async Task processnewjoin(List<ChkSchemepg> schemes, ChkPayments chk, SqlTransaction tran)
        {
            try
            {
                if (schemes == null || schemes.Count == 0)
                    throw new ArgumentException("Scheme list cannot be null or empty.");

                string remarks = chk.GenerateBy ?? string.Empty;
                string anniversaryDate = schemes[0].ANNIVERSARY_DATE == DateTime.MinValue
                    ? "1900/01/01"
                    : schemes[0].ANNIVERSARY_DATE.ToString("yyyy/MM/dd");

                string payamt = schemes[0].AMOUNT.ToString();
                string newCustomer = "Y";
                int sweight = 0;

                foreach (var scheme in schemes)
                {
                    string insertSchemeSql = "INSERTSCHEMEMAST";
                    var insertParams = new SqlParameter[]
                    {
                new SqlParameter("@NEWCUSTOMER", newCustomer),
                new SqlParameter("@COSTID", scheme.COSTID),
                new SqlParameter("@COMPANYID", scheme.COMPANYID),
                new SqlParameter("@SCHEMEID", scheme.SCHEMEID),
                new SqlParameter("@TITLE", string.Empty),
                new SqlParameter("@INITIAL", string.Empty),
                new SqlParameter("@PNAME", scheme.PNAME),
                new SqlParameter("@SNAME", string.Empty),
                new SqlParameter("@DOORNO", scheme.DOORNO?.ToUpper() ?? string.Empty),
                new SqlParameter("@ADDRESS1", scheme.ADDRESS1?.ToUpper() ?? string.Empty),
                new SqlParameter("@ADDRESS2", scheme.ADDRESS2?.ToUpper() ?? string.Empty),
                new SqlParameter("@AREA", scheme.AREA?.ToUpper() ?? string.Empty),
                new SqlParameter("@CITY", scheme.CITY?.ToUpper() ?? string.Empty),
                new SqlParameter("@STATE", scheme.STATE?.ToUpper() ?? string.Empty),
                new SqlParameter("@COUNTRY", string.Empty),
                new SqlParameter("@PINCODE", scheme.PINCODE?.ToUpper() ?? string.Empty),
                new SqlParameter("@PHONERES", string.Empty),
                new SqlParameter("@MOBILE", scheme.MOBILE),
                new SqlParameter("@EMAIL", scheme.EMAIL ?? string.Empty),
                new SqlParameter("@FAX", string.Empty),
                new SqlParameter("@PHONERES2", string.Empty),
                new SqlParameter("@MOBILE2", scheme.MOBILE),
                new SqlParameter("@STDCODE1", string.Empty),
                new SqlParameter("@STDCODE2", string.Empty),
                new SqlParameter("@DOB", string.Empty),
                new SqlParameter("@ANNIVERSARY_DATE", anniversaryDate),
                new SqlParameter("@ACTIVE", "Y"),
                new SqlParameter("@APPVER", string.Empty),
                new SqlParameter("@TEMPOTP", string.Empty),
                new SqlParameter("@AMOUNT", scheme.AMOUNT),
                new SqlParameter("@WEIGHT", scheme.WEIGHT),
                new SqlParameter("@SWEIGHT", sweight),
                new SqlParameter("@GRSWT", sweight),
                new SqlParameter("@RATE", scheme.RATE),
                new SqlParameter("@SRATE", string.Empty),
                new SqlParameter("@ACCODE", string.Empty),
                new SqlParameter("@MODEPAY", "R"),
                new SqlParameter("@INSTALLMENT", "1"),
                new SqlParameter("@REMARKS", remarks),
                new SqlParameter("@TRANID", scheme.TRANID),
                new SqlParameter("@PAYMENTID", scheme.PAYMENTID)
                    };

                    DataTable result = G_Obj.GetSP_ExecSqlQry(insertSchemeSql, G_Obj.Cn, insertParams, tran);

                    if (result.Rows.Count == 0 ||
                        string.IsNullOrWhiteSpace(result.Rows[0]["GROUPCODE"]?.ToString()) ||
                        string.IsNullOrWhiteSpace(result.Rows[0]["REGNO"]?.ToString()))
                    {
                        throw new Exception("SP execution failed: GROUPCODE or REGNO missing.");
                    }

                    string updateSql = $@"
                UPDATE SCHEMEPG
                SET MODEOFPAY = '{chk.PaymentMode?.ToUpper()}',
                    GENERATE = '{remarks.ToUpper()}'
                WHERE {(chk.TranId?.StartsWith("order", StringComparison.OrdinalIgnoreCase) == true
                                ? $"ORDERID = '{chk.TranId}'"
                                : $"TRANID = '{chk.TranId}'")}";

                    G_Obj.ExecSqlQry(updateSql, G_Obj.Cn, tran);

                }
            }
            catch (Exception ex)
            {
                tran?.Rollback();
                throw new Exception("Error in ProcessNewJoinAsync: " + ex.Message, ex);
            }
        }



        [HttpPost]
        [Route("TEST")]
        public IEnumerable<ChkSchemepg> BindSuccessdetails(string OrderID, string referenceid="")
        {
            if (string.IsNullOrEmpty(OrderID))
            {
                return Enumerable.Empty<ChkSchemepg>();
            }
            _stringBuilder.Clear();
            _stringBuilder.AppendLine("SELECT ");
            _stringBuilder.AppendLine("B.PNAME, B.DOORNO, B.ADDRESS1, B.ADDRESS2, B.AREA, B.CITY, ");
            _stringBuilder.AppendLine("(CASE WHEN B.STATE IS NULL OR B.STATE = '' THEN 'TN' ELSE B.STATE END) AS STATE, ");
            _stringBuilder.AppendLine("(CASE WHEN B.COUNTRY IS NULL OR B.COUNTRY = '' THEN 'India' ELSE B.COUNTRY END) AS COUNTRY, ");
            _stringBuilder.AppendLine("B.PINCODE, B.MOBILE, ");
            _stringBuilder.AppendLine("(CASE WHEN B.EMAIL IS NULL OR B.EMAIL = '' THEN 'test@gmail.com' ELSE B.EMAIL END) AS EMAIL, ");
            _stringBuilder.AppendLine("A.SCHEMEID, A.WEIGHT, A.RATE, A.INSTALLMENT, A.AMOUNT, A.UMOBILENO, A.TRANID, A.GROUPCODE, ");
            _stringBuilder.AppendLine("A.REGNO, A.RECEIPTNO, B.NOMENI, B.ANNIVERSARY_DATE ");
            _stringBuilder.AppendLine("FROM SCHEMEPG AS A ");
            if (!string.IsNullOrEmpty(referenceid))
                _stringBuilder.AppendLine(" INNER JOIN PERSONALINFO AS B ON A.UMOBILENO = B.MOBILE ");
            else
                _stringBuilder.AppendLine("LEFT JOIN PERSONALINFO AS B ON A.TRANID = B.PERSONALID ");

            _stringBuilder.AppendLine("INNER JOIN SCHEMEMAST S ON S.GROUPCODE = A.GROUPCODE AND S.REGNO = A.REGNO ");

             if (!string.IsNullOrEmpty(OrderID) && !string.IsNullOrEmpty(referenceid))
                _stringBuilder.AppendLine($" WHERE B.PERSONALID='{referenceid}' AND A.TRANID='{OrderID}'");
            else
            _stringBuilder.AppendLine($"WHERE A.TRANID = '{OrderID}'");

            DataTable dt = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
            return G_Obj.ConvertDataTable<ChkSchemepg>(dt);
        }
      
        public IEnumerable<Schemepg> BindUmobiledetails(string Umobile)
        {
            if (string.IsNullOrEmpty(Umobile))
            {
                return Enumerable.Empty<Schemepg>();
            }
            _stringBuilder.Clear();
            _stringBuilder.Append("SELECT B.PNAME, B.DOORNO, B.ADDRESS1, B.ADDRESS2, B.AREA, B.CITY, ")
                  .Append("(CASE WHEN ISNULL(B.STATE, '') = '' THEN 'TN' ELSE ISNULL(B.STATE, '') END) AS STATE, ")
                  .Append("(CASE WHEN ISNULL(B.COUNTRY, '') = '' THEN 'India' ELSE ISNULL(B.COUNTRY, '') END) AS COUNTRY, ")
                  .Append("B.PINCODE, B.MOBILE, ")
                  .Append("(CASE WHEN ISNULL(B.EMAIL, '') = '' THEN 'test@gmail.com' ELSE ISNULL(B.EMAIL, '') END) AS EMAIL, ")
                  .Append("A.SCHEMEID, A.WEIGHT, A.RATE, A.INSTALLMENT, A.AMOUNT, A.UMOBILENO, A.TRANID, A.GROUPCODE, A.REGNO, A.COMPANYID ")
                  .Append("FROM SCHEMEPG AS A ")
                  .Append("LEFT JOIN PERSONALINFO AS B ON A.TRANID = B.PERSONALID ")
                  .Append($"WHERE A.Umobileno ={Umobile} AND A.RESULT <> 'SUCCESS' AND ISNULL(A.RECEIPTNO, '') = ''");

            DataTable dt = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
            return G_Obj.ConvertDataTable<Schemepg>(dt);
        }
    
            public IEnumerable<custdet> Binddetails(String Orderid)
            {
                if (string.IsNullOrEmpty(Orderid))
                { return Enumerable.Empty<custdet>(); }
                StringBuilder _stringBuilder = new StringBuilder();

                _stringBuilder.Clear();
                _stringBuilder.Append("SELECT B.PNAME,B.DOORNO,B.ADRESS1,B.AREA,B.CITY,B.MOBILENO")
                    .Append("(CASE WHEN ISNULL(B.STATE,'')='' THEN 'TN' ELSE ISNULL(B.STATE,'') END) AS STATE,")
                    .Append("(CASE WHEN ISNULL(B.COUNTRY,'')='' THEN 'INDIA' ELSE ISNULL(B.COUNTRY,'')END AS COUNTRY,")
                    .Append("B.PINCODE,")
                    .Append("(CASE WHEN ISNULL(EMAIL,'')='' THEN 'test@gmail.com' ELSE ISNULL(EMAIL,'') END AS EMAIL,)")
                    .Append("A.GROUPCODE,A.REGNO,A.TRANDATE,A.TRANID FROM SCHEMEPG AS A LEFT JOIN PERSONALINFO AS B ON A.TRANID=B.PERSONALID ");
                DataTable dt = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                return G_Obj.ConvertDataTable<custdet>(dt);

            }
      

        [HttpGet]
        [Route("statusupdate")]
        public async Task<IHttpActionResult> statusupdate(string Result, string tranid, string modepay = "")
        {
            var tran = G_Obj.Cn.BeginTransaction();
            try
            {
                _stringBuilder.Clear();
                _stringBuilder.Append($"UPDATE SCHEMEPG SET RESULT='{Result}', VERIFIED='{"Y"}',MODEOFPAY='{modepay}' WHERE ISNULL(RECEIPTNO, '')=''");
                if (!string.IsNullOrEmpty(tranid) && tranid.StartsWith("order"))
                    _stringBuilder.Append($"AND ORDERID='{tranid}' AND RESULT<>'SUCCESS'");
                else
                    _stringBuilder.Append($"AND TRANID='{tranid}' AND RESULT<>'SUCCESS'");
                G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, tran);
                tran.Commit();
                return Ok("statusupdate successful.");
            }
            catch (Exception Ex)
            {
                tran.Rollback();
                return BadRequest(Ex.Message);
            }
        }





        [HttpPost]
        [Route("FnSchememast")]
        public async Task<int> FnSchememast(string OrderID, string Paymentid, string generate = "")
        {
            try
            {
                string strSql = "";
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                strSql = "INSERTSCHEMEMAST_MANUAL";
                SqlParameter[] parameters =
                {
                new SqlParameter("@MTRANID", OrderID),
                new SqlParameter("@MPAYMENTID", Paymentid),
                };
                G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, G_Obj.Tran);
                G_Obj.Tran.Commit();
                return 1;
            }

            catch (Exception Ex)
            {
                if (G_Obj.Tran != null)
                {
                    G_Obj.Tran.Rollback();
                }
                return 0;
            }
        }
        //http://65.0.216.174/SVVAPI/ProcessPayment/UpdateSchemePGQuit
        #region UpdateSchemePGQuit
        [HttpPost]
        [Route("UpdateSchemePGQuit")]
        public IHttpActionResult UpdateSchemePGQuit()
        {
            if (G_Obj.Cn.State != ConnectionState.Open)
            {
                G_Obj.Cn.Open();
            }
            var Tran = G_Obj.Cn.BeginTransaction();
            try
            {
                string strSql = "UPDATE_SCHEMEPG_QUIT";
                SqlParameter[] parameters = new SqlParameter[] { };
                G_Obj.SP_ExecSqlQry(strSql, G_Obj.Cn, parameters, Tran);
                Tran.Commit();
                return Ok("UPDATE_SCHEMEPG_QUIT executed successfully.");
            }
            catch (SqlException ex)
            {
                if (Tran != null)
                {
                    Tran.Rollback();
                }
                return Content(HttpStatusCode.BadRequest, new { error = "Exception: " + ex.Message });
            }
        }
        #endregion
        public async Task<IHttpActionResult> updatebankorderid(string Tranid, string bankorderid)
        {
            var tran = G_Obj.Cn.BeginTransaction();
            try
            {
                _stringBuilder.Clear();
                _stringBuilder.Append($"UPDATE SCHEMEPG SET BANKORDERID='{bankorderid}' WHERE TRANID='{Tranid}'");
                G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                tran.Commit();
                return Ok($"{Tranid}");
            }
            catch (Exception Ex)
            {
                tran.Rollback();
                return BadRequest(Ex.Message);
            }
        }

        //HDFC PAYMENT GATEWAY
        //PAYTM PAYMENT INTEGRATION

        public class PaymentRequest
        {
            public string OrderId { get; set; }
            public string Amount { get; set; }
            public string CustomerId { get; set; }
        }



        //ProcessPayment/initiatepaytm
        [HttpPost]
        [Route("initiatepaytm")]
        public async Task<IHttpActionResult> Initiate([FromBody]PaymentRequest request)
        {
            // Save Order in DB (Status = Pending)

            string paytmResponse = await InitiatePaytmPaymentAsync(
                request.OrderId,
                request.Amount,
                request.CustomerId);

            return Ok(JsonConvert.DeserializeObject(paytmResponse));
        }

        private IActionResult Content(string paytmResponse, string v)
        {
            throw new NotImplementedException();
        }

        public async Task<string> InitiatePaytmPaymentAsync(string orderId,string amount,string customerId)
        {
        string mid = "rJWzOr10770674724816";
        string merchantKey = "5G_bfQt2WBgneX7_";

        var body = new
        {
            requestType = "Payment",
            mid = mid,
            websiteName = "WEBSTAGING",   // DEFAULT for production
            orderId = orderId,
            callbackUrl = $"https://securestage.paytmpayments.com/theia/paytmCallback?ORDER_ID={orderId}",
            txnAmount = new
            {
                value = amount,
                currency = "INR"
            },
            userInfo = new
            {
                custId = customerId
            }
        };

        string bodyString = JsonConvert.SerializeObject(body);

            // Generate Checksum
            string checksum = Checksum.generateSignature(bodyString, merchantKey);

            var request = new
        {
            body = body,
            head = new
            {
                signature = checksum
            }
        };

        string requestJson = JsonConvert.SerializeObject(request);

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.PostAsync(
                    $"https://securestage.paytmpayments.com/theia/api/v1/initiateTransaction?mid={mid}&orderId={orderId}",
                    new StringContent(requestJson, Encoding.UTF8, "application/json"));

                string responseJson = await response.Content.ReadAsStringAsync();

                return responseJson;
            }
           
    }


        private bool VerifyPaytmChecksum(
            Dictionary<string, string> values,
            string checksum)
        {
            values.Remove("CHECKSUMHASH");

            // Official Paytm checksum verification
            return Checksum.verifySignature(
                values,
                "5G_bfQt2WBgneX7_",
                checksum);
        }

        public class TransactionStatusResult
        {
            public bool IsSuccess { get; set; }
            public string resultStatus { get; set; }
            public string BankTxnId { get; set; }
            public string PaymentMode { get; set; }
        }
        private async Task<TransactionStatusResult> VerifyTransaction(string orderId)
        {
            string mid = "rJWzOr10770674724816";
            string merchantKey = "5G_bfQt2WBgneX7_";

            var body = new
            {
                mid = mid,
                orderId = orderId
            };

            string bodyString =
                JsonConvert.SerializeObject(body);

            string checksum =
                Checksum.generateSignature(bodyString, merchantKey);

            var request = new
            {
                body = body,
                head = new
                {
                    signature = checksum
                }
            };

            string json =
                JsonConvert.SerializeObject(request);

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage response =
                    await client.PostAsync(
                        "https://securestage.paytmpayments.com/v3/order/status",
                        new StringContent(
                            json,
                            Encoding.UTF8,
                            "application/json"));

                string result =
                    await response.Content.ReadAsStringAsync();

                dynamic obj =
                    JsonConvert.DeserializeObject(result);
                return new TransactionStatusResult
                {
                    IsSuccess = obj.body.resultInfo.resultStatus == "TXN_SUCCESS",
                    resultStatus = obj.body.resultInfo.resultStatus,
                    BankTxnId = obj.body.bankTxnId != null ? obj.body.bankTxnId.ToString() : "",
                    PaymentMode = obj.body.paymentMode != null ? obj.body.paymentMode.ToString() : ""
                };
            }
        }

        public class VerifyRequest
        {
            public string OrderId { get; set; }
          
        }
        [HttpPost]
        [Route("verifypayment")]
        public async Task<IHttpActionResult> VerifyPayment([FromBody] VerifyRequest req)
        {
            TransactionStatusResult result = await VerifyTransaction(req.OrderId);

            if (result.IsSuccess)
            {

                ChkPayments chk = new ChkPayments
                {
                    Result = "SUCCESS",
                    TranId = req.OrderId,
                    PaymentId = result.BankTxnId,
                    PaymentMode = result.PaymentMode,
                    GenerateBy = "",
                    Referenceid = ""
                };

                await ProcessPayment(chk);
                // Update DB
                return Ok(new
                {
                    status = "SUCCESS"
                });

            }
            else
            {
                SqlTransaction trandb = G_Obj.Cn.BeginTransaction();
                string updateFailed = @"
                        UPDATE SCHEMEPG
                        SET RESULT = @result
                        WHERE TRANID = @tranId
                          AND ISNULL(RESULT,'') <> 'SUCCESS'";

                G_Obj._GetSqlValue(
                    updateFailed,
                    G_Obj.Cn,
                    trandb,
                    new SqlParameter("@result", result.resultStatus),
                    new SqlParameter("@tranId", req.OrderId));

                trandb.Commit();

                G_Obj.LogError(new Exception(result.resultStatus + " updated for " + req.OrderId));

                return Ok(new
                {
                    status = "FAILED"
                });
            }

              
        }

    }
}
