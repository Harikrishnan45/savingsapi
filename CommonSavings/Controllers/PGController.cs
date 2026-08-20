using Razorpay.Api;
using System;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;
using RestSharp;
using RestClient = RestSharp.RestClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Net;

namespace CommonSavings.Controllers
{
    [RoutePrefix("PG")]
    public class PGController : ApiController
    {
         GlobalMethods G_Obj = new GlobalMethods();
        StringBuilder _stringBuilder = new StringBuilder();
        // public string returnUrl = System.Configuration.ConfigurationManager.AppSettings["returnUrl"].ToString();

        //Checked and Verified--JP
        #region Gettransactiondetails
        [HttpGet]
        [Route("GetPGdet")]
        public IHttpActionResult GetPGdet(string groupcode, string regno)
        {
            try
            {
                _stringBuilder.Append($"SELECT TOP 20 TRANID,TRANDATE,GROUPCODE,REGNO,INSTALLMENT,AMOUNT,RATE,WEIGHT,RECEIPTNO,RESULT,GENERATE,");
                _stringBuilder.AppendLine($"PAYMENTID,ACTUALTIME,ENTREFNO,ROWID FROM {G_Obj.savingsdb}..SCHEMEPG WHERE groupcode='{groupcode}' and regno='{regno}' ORDER BY ROWID DESC");
                var result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = result.AsEnumerable().Select(a => new Gettransdet
                {
                    TRANID = a["TRANID"].ToString(),
                    GROUPCODE = string.IsNullOrEmpty(a["GROUPCODE"].ToString()) ? "Nil" : a["GROUPCODE"].ToString(),
                    REGNO = a["REGNO"].ToString() == "0" ? "Nil" : a["REGNO"].ToString(),
                    INSTALLMENT = a["INSTALLMENT"].ToString(),
                    AMOUNT = a["AMOUNT"].ToString(),
                    RATE = a["RATE"].ToString(),
                    WEIGHT = a["WEIGHT"].ToString(),
                    RECEIPTNO = string.IsNullOrEmpty(a["RECEIPTNO"].ToString()) ? "Nil" : a["RECEIPTNO"].ToString(),
                    RESULT = a["RESULT"].ToString(),
                    GENERATE = string.IsNullOrEmpty(a["GENERATE"].ToString()) ? "Nil" : a["GENERATE"].ToString(),
                    PAYMENTID = string.IsNullOrEmpty(a["PAYMENTID"].ToString()) ? "Nil" : a["PAYMENTID"].ToString(),
                    ENTREFNO = string.IsNullOrEmpty(a["ENTREFNO"].ToString()) ? "Nil" : a["ENTREFNO"].ToString(),
                    DATE = string.IsNullOrEmpty(a["TRANDATE"].ToString()) || string.IsNullOrEmpty(a["ACTUALTIME"].ToString())
                   ? "Invalid Date or Time"
                   : $"{DateTime.Parse(a["TRANDATE"].ToString()).ToString("MMM dd")}{GetDaySuffix(int.Parse(DateTime.Parse(a["TRANDATE"].ToString()).ToString("dd")))} {DateTime.Parse(a["TRANDATE"].ToString()).Year}, " +
                     $"{DateTime.Parse(a["ACTUALTIME"].ToString()).ToString("h:mm tt")}",
                    ROWID = a["ROWID"].ToString()

                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        
        public string GetDaySuffix(int day)
        {
            if (day >= 11 && day <= 13)
                return "th";
            switch (day % 10)
            {
                case 1: return "st";
                case 2: return "nd";
                case 3: return "rd";
                default: return "th";
            }
        }
        #endregion

        #region GettransactiondetMob
        [HttpGet]
        [Route("GetPGdetMob")]
        public IHttpActionResult GetPGdetbyMob(string mobileno)
        {
            try
            {
                _stringBuilder.Append($"SELECT  TRANID,TRANDATE,GROUPCODE,REGNO,INSTALLMENT,AMOUNT,RATE,WEIGHT,RECEIPTNO,RESULT,GENERATE,");
                _stringBuilder.AppendLine($"PAYMENTID,ACTUALTIME,ENTREFNO,ROWID FROM {G_Obj.savingsdb}..SCHEMEPG WHERE umobileno='{mobileno}' ORDER BY ROWID DESC");
                var result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = result.AsEnumerable().Select(a => new Gettransdet
                {
                    TRANID = a["TRANID"].ToString(),
                    GROUPCODE = string.IsNullOrEmpty(a["GROUPCODE"].ToString()) ? "Nil" : a["GROUPCODE"].ToString(),
                    REGNO = a["REGNO"].ToString() == "0" ? "Nil" : a["REGNO"].ToString(),
                    INSTALLMENT = a["INSTALLMENT"].ToString(),
                    AMOUNT = a["AMOUNT"].ToString(),
                    RATE = a["RATE"].ToString(),
                    WEIGHT = a["WEIGHT"].ToString(),
                    RECEIPTNO = string.IsNullOrEmpty(a["RECEIPTNO"].ToString()) ? "Nil" : a["RECEIPTNO"].ToString(),
                    RESULT = a["RESULT"].ToString(),
                    GENERATE = string.IsNullOrEmpty(a["GENERATE"].ToString()) ? "Nil" : a["GENERATE"].ToString(),
                    PAYMENTID = string.IsNullOrEmpty(a["PAYMENTID"].ToString()) ? "Nil" : a["PAYMENTID"].ToString(),
                    ENTREFNO = string.IsNullOrEmpty(a["ENTREFNO"].ToString()) ? "Nil" : a["ENTREFNO"].ToString(),
                    DATE = string.IsNullOrEmpty(a["TRANDATE"].ToString()) || string.IsNullOrEmpty(a["ACTUALTIME"].ToString())
                   ? "Invalid Date or Time"
                   : $"{DateTime.Parse(a["TRANDATE"].ToString()).ToString("MMM dd")}{GetDaySuffix(int.Parse(DateTime.Parse(a["TRANDATE"].ToString()).ToString("dd")))} {DateTime.Parse(a["TRANDATE"].ToString()).Year}, " +
                     $"{DateTime.Parse(a["ACTUALTIME"].ToString()).ToString("h:mm tt")}",
                    ROWID = a["ROWID"].ToString()

                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion
        #region GettransactiondetSchemeId
        [HttpGet]
        [Route("GetPGdetbySchemid")]
        public IHttpActionResult GetPGdetbySchemid(string schemeid,string mobile)
        {
            try
            {
                _stringBuilder.Append($"SELECT  TRANID,TRANDATE,GROUPCODE,REGNO,INSTALLMENT,AMOUNT,RATE,WEIGHT,RECEIPTNO,RESULT,GENERATE,");
                _stringBuilder.AppendLine($"PAYMENTID,ACTUALTIME,ENTREFNO,ROWID FROM {G_Obj.savingsdb}..SCHEMEPG WHERE SCHEMEID='{schemeid}' AND UMOBILENO='{mobile}' ORDER BY ROWID DESC");
                var result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = result.AsEnumerable().Select(a => new Gettransdet
                {
                    TRANID = a["TRANID"].ToString(),
                    GROUPCODE = string.IsNullOrEmpty(a["GROUPCODE"].ToString()) ? "Nil" : a["GROUPCODE"].ToString(),
                    REGNO = a["REGNO"].ToString() == "0" ? "Nil" : a["REGNO"].ToString(),
                    INSTALLMENT = a["INSTALLMENT"].ToString(),
                    AMOUNT = a["AMOUNT"].ToString(),
                    RATE = a["RATE"].ToString(),
                    WEIGHT = a["WEIGHT"].ToString(),
                    RECEIPTNO = string.IsNullOrEmpty(a["RECEIPTNO"].ToString()) ? "Nil" : a["RECEIPTNO"].ToString(),
                    RESULT = a["RESULT"].ToString(),
                    GENERATE = string.IsNullOrEmpty(a["GENERATE"].ToString()) ? "Nil" : a["GENERATE"].ToString(),
                    PAYMENTID = string.IsNullOrEmpty(a["PAYMENTID"].ToString()) ? "Nil" : a["PAYMENTID"].ToString(),
                    ENTREFNO = string.IsNullOrEmpty(a["ENTREFNO"].ToString()) ? "Nil" : a["ENTREFNO"].ToString(),
                    DATE = string.IsNullOrEmpty(a["TRANDATE"].ToString()) || string.IsNullOrEmpty(a["ACTUALTIME"].ToString())
                   ? "Invalid Date or Time"
                   : $"{DateTime.Parse(a["TRANDATE"].ToString()).ToString("MMM dd")}{GetDaySuffix(int.Parse(DateTime.Parse(a["TRANDATE"].ToString()).ToString("dd")))} {DateTime.Parse(a["TRANDATE"].ToString()).Year}, " +
                     $"{DateTime.Parse(a["ACTUALTIME"].ToString()).ToString("h:mm tt")}",
                    ROWID = a["ROWID"].ToString()

                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion

        #region UpdateOrderID
        [HttpPost]
        [Route("UpdateOrderID")]
        public IHttpActionResult UpdateOrderID(string orderid, string tranid)
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                _stringBuilder.Append($"UPDATE SCHEMEPG SET ORDERID = '{orderid}' WHERE TRANID = '{tranid}'");
                G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                G_Obj.Tran.Commit();
                return Ok("1");
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion


        //#region technoprocess
        //public class Pgmodal
        //{
        //    public string appId { get; set; }
        //    public string orderId { get; set; }
        //    public string orderAmount { get; set; }
        //    public string orderCurrency { get; set; }
        //    public string orderNote { get; set; }
        //    public string customerName { get; set; }
        //    public string customerEmail { get; set; }
        //    public string customerPhone { get; set; }
        //    public string notifyUrl { get; set; }
        //    public string returnUrl { get; set; }
        //}


        //ChkPayments chk = new ChkPayments();
        //Pgmodal model = new Pgmodal();

        public class Mswipe
        {
            public string VersionNo { get; set; }
            public string invoice_id { get; set; }
            public string RefId { get; set; }
            public string SessionToken { get; set; }
            public string imeino { get; set; }
            public string email_id { get; set; }
            public string device_id { get; set; }
        
            public string custcode { get; set; }
            public string redirect_url { get; set; }
            public string IsSendSMS { get; set; }
            public string paymentreason { get; set; }
            public string ConvAllow { get; set; }
            public string MobileNo { get; set; }
            public string ApplicationId { get; set; }
            public string ChannelId { get; set; }
            public string ClientId { get; set; }
            public string user_id { get; set; }
            public string LinkValidity { get; set; }
            public string request_id { get; set; }
    
            public decimal Amount { get; set; }
        }
        public IEnumerable<custdet> Binddetails(String Orderid)
        {
            if (string.IsNullOrEmpty(Orderid))
            { return Enumerable.Empty<custdet>(); }
            StringBuilder _stringBuilder = new StringBuilder();

            _stringBuilder.Clear();
            _stringBuilder.Append("SELECT B.PNAME,B.DOORNO,B.ADRESS1,B.AREA,B.CITY,B.MOBILENO,")
                .Append("(CASE WHEN ISNULL(B.STATE,'')='' THEN 'TN' ELSE ISNULL(B.STATE,'') END) AS STATE,")
                .Append("(CASE WHEN ISNULL(B.COUNTRY,'')='' THEN 'INDIA' ELSE ISNULL(B.COUNTRY,'')END AS COUNTRY,")
                .Append("B.PINCODE,")
                .Append("(CASE WHEN ISNULL(EMAIL,'')='' THEN 'test@gmail.com' ELSE ISNULL(EMAIL,'') END AS EMAIL,)")
                .Append("A.GROUPCODE,A.REGNO,A.TRANDATE,A.TRANID FROM SCHEMEPG AS A LEFT JOIN PERSONALINFO AS B ON A.TRANID=B.PERSONALID ");
            DataTable dt = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
            return G_Obj.ConvertDataTable<custdet>(dt);

        }
        public class MswipeResponse
        {
            public string txn_id { get; set; }

            public string status { get; set; }

            public string smslink { get; set; }

            public string MessageContent { get; set; }

            public string ExtraNote1 { get; set; }

            public string ExtraNote2 { get; set; }

            public string ExtraNote3 { get; set; }

            public string ExtraNote4 { get; set; }

            public string ExtraNote5 { get; set; }

            public string responsecode { get; set; }

            public string responsemessage { get; set; }
        }
        //PG/Mwipe?Orderid=t125632548966458
        [HttpGet]
        [Route("Mwipe")]
        public async Task<HttpResponseMessage> MswiperequestAsync(string Orderid)
        {
            try
            {
                Binddetails(Orderid);
                DataTable dtscheme = new DataTable();
                dtscheme = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                if (dtscheme == null || dtscheme.Rows.Count == 0)
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.NotFound,
                        "No details found for Orderid: " + Orderid
                    );
                }
                DataRow row = dtscheme.Rows[0];

                // Get values from database
                string Amount = row["AMOUNT"]?.ToString();
                string Mobileno = row["MOBILENO"]?.ToString();
                string Custcode = row["CUSTCODE"]?.ToString();
                string userId = row["USER_ID"]?.ToString();
                string emailId = row["EMAIL_ID"]?.ToString();

                // You can either use Orderid directly
                // or get invoice/request IDs from DB
                string invoiceId = row["INVOICE_ID"]?.ToString();
                string requestId = row["REQUEST_ID"]?.ToString();

                // If these columns are not available in DB,
                // you can generate/use Orderid
                if (string.IsNullOrWhiteSpace(invoiceId))
                    invoiceId = Orderid;

                if (string.IsNullOrWhiteSpace(requestId))
                    requestId = Orderid;
                var client = new RestClient(
                    "https://dcuat.mswipetech.co.in/ipg/api/MswipePayment"
                );

                var request = new RestRequest("", Method.Post);

                request.AddHeader("Content-Type", "application/json");

                var body = new
                {
                    amount = Amount,
                    mobileno = Mobileno,
                    custcode = Custcode,
                    user_id = userId,

                    sessiontoken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6Ik1TVypQQkxOQUw5NDAwMDU3NTYzYXBpcGJsIiwibmJmIjoxNzg2MzYzOTY1LCJleHAiOjE3ODg1MjM5NjUsImlhdCI6MTc4NjM2Mzk2NSwiaXNzIjoibXN3aXBldGVjaC5jby5pbiIsImF1ZCI6Im1zd2lwZXRlY2guY28uaW4iLCJBcHBsaWNhdGlvbiI6InBibCJ9.f9DSShNeMjgZgrn7DDh2NqU2fQbH8TbFf7ugvlrCheM",

                    versionno = "VER4.0.0",
                    imeino = "",
                    email_id = emailId,

                    invoice_id = invoiceId,
                    request_id = requestId,

                    device_id = "",

                    addlnote1 = "",
                    addlnote2 = "",
                    addlnote3 = "",
                    addlnote4 = "",
                    addlnote5 = "",
                    addlnote6 = "",
                    addlnote7 = "",
                    addlnote8 = "",
                    addlnote9 = "",
                    addlnote10 = "",

                    IsSendSMS = true,

                    redirect_url = "http://www.google.com",

                    ApplicationId = "api",
                    ChannelId = "pbl",
                    ClientId = "MSW*PBLNAL9400057563"
                };

                request.AddJsonBody(body);

                RestResponse response = await client.ExecuteAsync(request);

                if (response == null)
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.InternalServerError,
                        "MSwipe response is null"
                    );
                }

                Console.WriteLine("MSWIPE RESPONSE:");
                Console.WriteLine(response.Content);

                // Deserialize MSwipe response
                var msResponse = JsonConvert.DeserializeObject<MswipeResponse>(
                    response.Content
                );

                if (msResponse == null)
                {
                    return Request.CreateErrorResponse(
                        HttpStatusCode.InternalServerError,
                        "Unable to deserialize MSwipe response"
                    );
                }

                if (msResponse.status == "True" &&
                    !string.IsNullOrEmpty(msResponse.smslink))
                {
                    // Redirect browser to MSwipe payment page
                    return Request.CreateResponse(
                        HttpStatusCode.Redirect,
                        msResponse.smslink
                    );
                }

                return Request.CreateResponse(
                    HttpStatusCode.BadRequest,
                    msResponse
                );
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(
                    HttpStatusCode.InternalServerError,
                    ex.ToString()
                );
            }
        }
        //[HttpGet]
        //[Route("Mwipe")]
        //public async Task MswiperequestAsync(string Orderid)
        //{
        //         //Binddetails(Orderid);
        //         //var client = new RestClient("https://pbl.Mswipeota.com/MPG/api/IPG/InitMswipeIPGTrx");live
        //         var client = new RestClient("https://dcuat.mswipetech.co.in/ipg/api/MswipePayment");//uat
        //    RestRequest request = new RestRequest("", Method.Post);
        //    request.AddHeader("Content-Type", "application/json");
        //    Mswipe m1 = new Mswipe();
        //    m1.VersionNo = "VER4.0.0";
        //    m1.invoice_id = "Tset2356465654";
        //    m1.SessionToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6Ik1TVypQQkxOQUw5NDAwMDU3NTYzYXBpcGJsIiwibmJmIjoxNzg1OTE1NjI1LCJleHAiOjE3ODgwNzU2MjUsImlhdCI6MTc4NTkxNTYyNSwiaXNzIjoibXN3aXBldGVjaC5jby5pbiIsImF1ZCI6Im1zd2lwZXRlY2guY28uaW4iLCJBcHBsaWNhdGlvbiI6InBibCJ9.Vk22eApjfPUaKAr5IO2h-aJQFoAzjCSkqGyrhC2wZOE";
        //    m1.MobileNo = "8838796158";
        //    m1.Amount = 100;
        //    m1.custcode = "1170000288";
        //    m1.user_id = "7397783886";
        //    m1.imeino = "";
        //    m1.email_id = "test@test.com";
        //    m1.request_id = "T253658964";
        //    m1.device_id = "";
        //    m1.ConvAllow = "false";
        //    m1.LinkValidity = "";
        //    m1.paymentreason = "";
        //    m1.redirect_url = "https://localhost:44312/";
        //    m1.IsSendSMS = "false";
        //    m1.ApplicationId = "api";
        //    m1.ChannelId = "pbl";
        //    m1.ClientId = "MSW*PBLNAL9400057563";
        //    request.AddJsonBody(m1);
        //    RestResponse response = await client.ExecuteAsync(request);
        //    Console.WriteLine(response.StatusCode);
        //    Console.WriteLine(response.Content);
        //    Console.WriteLine(response.ErrorMessage);



        //    Console.WriteLine(response.Content);
        //}
        //[HttpGet]
        //[Route("Techprocess")]
        //public void TechprocessRequest(string OrderId)
        //{
        //    ppc.BindSuccessdetails(OrderId);
        //    DataTable dtscheme = new DataTable();
        //    dtscheme = G_Obj.GetSqlData(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
        //    string cancelreturnUrl = System.Configuration.ConfigurationManager.AppSettings["cancelreturnUrl"].ToString() + "/pg/response.aspx?ORDER=" + dtscheme.Rows[0]["TRANID"].ToString();
        //    //string cancelreturnUrl = System.Configuration.ConfigurationManager.AppSettings["cancelreturnUrl"].ToString() + "?ORDERID=" + dtscheme.Rows[0]["TRANID"].ToString();
        //    //string returnurl = System.Configuration.ConfigurationManager.AppSettings["URL"].ToString() + "/pg/response.aspx?ORDER=" + dtscheme.Rows[0]["TRANID"].ToString();
        //    model.appId = System.Configuration.ConfigurationManager.AppSettings["APPID"].ToString();
        //    model.customerEmail = dtscheme.Rows[0]["EMAIL"].ToString();
        //    model.customerName = dtscheme.Rows[0]["PNAME"].ToString();
        //    model.customerPhone = dtscheme.Rows[0]["UMOBILENO"].ToString();
        //    model.orderAmount = Math.Round(Convert.ToDouble(dtscheme.Compute("SUM(AMOUNT)", ""))).ToString() + "00";
        //    model.orderCurrency = "INR";
        //    model.orderId = dtscheme.Rows[0]["TRANID"].ToString();
        //    if (dtscheme.Rows[0]["INSTALLMENT"].ToString() == "1")
        //        model.orderNote = "NEW-0";
        //    else
        //        model.orderNote = dtscheme.Rows[0]["GROUPCODE"].ToString() + "-" + dtscheme.Rows[0]["REGNO"].ToString();
        //    model.notifyUrl = returnUrl;
        //    model.returnUrl = returnUrl;
        //    string secretKey = System.Configuration.ConfigurationManager.AppSettings["KEY"].ToString();
        //    string mode = System.Configuration.ConfigurationManager.AppSettings["mode"].ToString();
        //    RazorpayClient client = new RazorpayClient(model.appId, secretKey);
        //    Dictionary<string, object> options = new Dictionary<string, object>();
        //    options.Add("amount", model.orderAmount);
        //    options.Add("currency", "INR");
        //    options.Add("payment_capture", "1");
        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls | SecurityProtocolType.Ssl3;
        //    Order order = client.Order.Create(options);
        //    options.Add("key_id", model.appId);
        //    options.Add("order_id", order.Attributes["id"].Value);
        //Binddetails(model.orderId);
        //    ppc.updatebankorderid(model.orderId, order.Attributes["id"].Value);
        //    string tranID = model.orderId;
        //    options.Add("id", model.orderId);
        //    options.Add("name", model.customerName);
        //    options.Add("description", model.orderNote);
        //    options.Add("prefill[name]", model.customerName);
        //    options.Add("prefill[contact]", model.customerPhone);
        //    options.Add("prefill[email]", model.customerEmail);
        //    options.Add("callback_url", returnUrl);
        //    options.Add("cancel_url", cancelreturnUrl);
        //    try
        //    {

        //        string outputHTML = "<html>";
        //        outputHTML += "<head>";
        //        outputHTML += "<title>Payment Gateway</title>";
        //        outputHTML += "</head>";
        //        outputHTML += "<body>";
        //        outputHTML += "<center><h2>Please do not refresh this page...</h2></center>";
        //        outputHTML += "<form method='post' action='https://secure.techprocess.co.in/gateway/processTransaction' name='f1'>";

        //        foreach (string key in options.Keys)
        //        {
        //            outputHTML += "<input type='hidden' name='" + key + "' value='" + options[key] + "'>";
        //        }

        //        outputHTML += "<script type='text/javascript'>";
        //        outputHTML += "document.f1.submit();";
        //        outputHTML += "</script>";
        //        outputHTML += "</form>";
        //        outputHTML += "</body>";
        //        outputHTML += "</html>";
        //        //Response.Write(outputHTML);
        //    }
        //    catch (Exception Ex)
        //    {
        //        //Response.Write("Exception message: " + Ex.InnerException.Message.ToString());
        //    }
        //}
        //#endregion
    }
}