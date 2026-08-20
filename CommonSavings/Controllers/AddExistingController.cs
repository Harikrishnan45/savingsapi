using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;

namespace CommonSavings.Controllers
{
    [RoutePrefix("AddExisting")]
    public class AddExistingController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        public GlobalMethods G_Obj = new GlobalMethods();

        //Checked and Verified--JP
        //AddExisting/AddExisting?Groupcode=INDG&regno=12
        #region GetAddExisting
        [HttpGet]
        [Route("AddExisting")]
        public async Task<IHttpActionResult> AddExistingAsync(string groupcode, string regno)
        {
            if (string.IsNullOrEmpty(groupcode) || string.IsNullOrEmpty(regno))
            {
                return BadRequest("GroupCode and RegNo are required.");
            }

            try
            {
                // CHECK ACCOUNT EXISTS OR NOT 
                string chqSchmeExists = @"
                SELECT *
                FROM SCHEMEMAST 
                WHERE GROUPCODE = @groupcode 
                AND REGNO = @regno ";
                var ExistsresultTable = G_Obj._GetSqlValue(chqSchmeExists, G_Obj.Cn, null,
                    new SqlParameter("@groupcode", groupcode),
                    new SqlParameter("@regno", regno)) as DataTable;
                if (ExistsresultTable.Rows.Count == 0)
                {
                    return BadRequest("Scheme not Found");
                }
                // CHECK IF ACCOUNT EXISTS REGISTERED OR NOT 
                string selectExistQry = @"
                SELECT PNAME, EMAIL, MOBILENO 
                FROM SCHEMEMAST 
                WHERE GROUPCODE = @groupcode 
                AND REGNO = @regno 
                AND ISNULL(ACTIVE, '') <> ''";

                var resultTable = G_Obj._GetSqlValue(selectExistQry, G_Obj.Cn, null,
                    new SqlParameter("@groupcode", groupcode),
                    new SqlParameter("@regno", regno)) as DataTable;
                if (resultTable.Rows.Count != 0)
                {
                    string mobile = resultTable.Rows[0]["MOBILENO"].ToString();

                    if (mobile.Length > 4)
                    {
                        mobile = new string('*', mobile.Length - 4) + mobile.Substring(mobile.Length - 4);
                    }

                    return BadRequest($"Groupcode and regno are already registered with {mobile}");
                }

                // CHECK ACCOUNT EXISTS AND PROCEED TO ADD EXISTING
                string selectQuery = @"
                SELECT PNAME, EMAIL, MOBILENO 
                FROM SCHEMEMAST 
                WHERE GROUPCODE = @groupcode 
                AND REGNO = @regno 
                AND ISNULL(ACTIVE, '') = ''";

                var addexisttable = G_Obj._GetSqlValue(selectQuery, G_Obj.Cn, null,
                    new SqlParameter("@groupcode", groupcode),
                    new SqlParameter("@regno", regno)) as DataTable;
               
               
                string otp = null;
                string mobileNo = addexisttable.Rows[0]["MOBILENO"].ToString();
                string email = addexisttable.Rows[0]["EMAIL"].ToString();

                if (mobileNo.Length >= 10)
                {
                    string otpMessageQuery = "SELECT TEMPLATE_DESC FROM SMSTEMPLATE WHERE TEMPLATE_NAME = 'SMS_ADDEX'";
                    string StrMsg = G_Obj.GetSqlValue(otpMessageQuery, G_Obj.Cn, null) as string;
                    StrMsg = StrMsg.Replace("<GROUPCODE>", groupcode).Replace("<REGNO>", regno);

                    (string smsResult, string generatedOtp) = await G_Obj.GenerateOTP(mobileNo, email, StrMsg);
                    await SendWhatsappMsgAKT(mobileNo, "SMS_ADDEX", generatedOtp,groupcode,regno);
                    //await SendWhatsappMsgMallika(mobileNo, generatedOtp);
                    otp = generatedOtp;
                }

                using (var transaction = G_Obj.Cn.BeginTransaction())
                {
                    try
                    {
                        string updateSql = @"
                    UPDATE SCHEMEMAST 
                    SET TEMPOTP = @otp 
                    WHERE GROUPCODE = @groupcode 
                    AND REGNO = @regno 
                    AND ISNULL(ACTIVE, '') = ''";

                        G_Obj._GetSqlValue(updateSql, G_Obj.Cn, transaction,
                            new SqlParameter("@groupcode", groupcode),
                            new SqlParameter("@otp", otp),
                            new SqlParameter("@regno", regno));

                        transaction.Commit(); 
                    }
                    catch (Exception Ex)
                    {
                        transaction.Rollback(); 
                        throw new Exception("Error updating the database.", Ex); 
                    }
                }

                var response = addexisttable.AsEnumerable().Select(x => new addex
                {
                    pname = x.Field<string>("PNAME"),
                    email = x.Field<string>("EMAIL"),
                    mobileno = x.Field<string>("MOBILENO"),
                    otp = otp
                }).ToList();

                return Ok(response);
            }
            catch (Exception Ex)
            {
                G_Obj.LogError(Ex);
                return BadRequest(Ex.Message);
            }
        }


        #endregion

        //Checked and Verified--JP






        //Checked and Verified--JP
        //AddExisting/CheckAddExistingWithMobile?Groupcode=INDG&regno=12
        #region CheckAddExistingWithMobile
        [HttpGet]
        [Route("CheckAddExistingWithMobile")]
        public IHttpActionResult CheckAddExistingWithMobile(string GroupCode, string RegNo)
        {
            try
            {
                string result = "0"; 

                string query = $"SELECT COUNT(*) FROM SCHEMEMAST WHERE GROUPCODE ='{GroupCode}' AND REGNO = '{RegNo}' AND ISNULL(ACTIVE, '') = '' AND ISNULL(DOCLOSE, '') = ''";

                var countResult = G_Obj.GetSqlValue(query, G_Obj.Cn, null);

                if (countResult.ToString() == "0") 
                {
                    string detailQuery = $" SELECT DOCLOSE, ISNULL(ACTIVE, '') AS ACTIVE, UMOBILENO FROM SCHEMEMAST WHERE GROUPCODE = '{GroupCode}' AND REGNO = '{RegNo}'";

                    DataTable dt = G_Obj.GetDataTable(detailQuery, G_Obj.Cn, null);

                    if (dt != null && dt.Rows.Count > 0)
                    {
                        string active = dt.Rows[0]["ACTIVE"].ToString();
                        string doclose = dt.Rows[0]["DOCLOSE"].ToString();
                        string umobileno = dt.Rows[0]["UMOBILENO"].ToString();

                        if (!string.IsNullOrEmpty(active))
                        {
                            result = umobileno.Substring(umobileno.Length - 4); 
                        }
                        else if (!string.IsNullOrEmpty(doclose))
                        {
                            result = "CLOSED"; 
                        }
                    }
                    else
                    {
                        result = "NOTFOUND"; 
                    }
                }

                return Ok(result); 
            }
            catch (Exception Ex)
            {
                G_Obj.LogError(Ex);
                return BadRequest(Ex.Message);
            }
        }
        #endregion

        #region WHATSAPPMALLIKAOTP
        //MALLIKA WHATSAPP
        [HttpGet]
        [Route("SendWhatsappMsgMallika")]
        public async Task<IHttpActionResult> SendWhatsappMsgMallika(string Mobileno, string otp)
        {

            if (string.IsNullOrEmpty(Mobileno))
            {
                return BadRequest("Mobileno should not be empty.");
            }

            if (string.IsNullOrEmpty(otp))
            {
                return BadRequest("OTP should not be empty.");
            }

            var response = await MallikaWATrrigger(Mobileno, otp);
            if (response.IsSuccessStatusCode)
            {
                return Ok("OTP sent successfully.");
            }
            else
            {
                return Content(response.StatusCode, "Failed to send OTP.");
            }
        }
        //
        [HttpPost]
        [Route("WhatsappMallika")]
        public async Task<HttpResponseMessage> MallikaWATrrigger(string Mobileno, string otp)
        {

            string dbmobileno = Mobileno.StartsWith("91") ? Mobileno : "91" + Mobileno;
            string tokenQuery = $"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPP_TOKEN'";
            string accessToken = G_Obj.GetSqlValue(tokenQuery, G_Obj.Cn, null);

            string smsurl = $"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPP_URL'";
            string whatsappurl = G_Obj.GetSqlValue(smsurl, G_Obj.Cn, null);



            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var url = whatsappurl;
                var body = new
                {
                    to = $"{dbmobileno}",
                    type = "template",
                    templateName = "request",
                    copyCodeParam = $"{otp}"

                };

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                return await client.PostAsync(url, content);
            }
        }
        #endregion

        #region
        [HttpPost]
        [Route("SendWhatsappMsgAkt")]
        public async Task<IHttpActionResult> SendWhatsappMsgAKT([FromUri] string Mobileno, [FromUri] string template, string otp = "", string groupcode="",string regno="")
        {
            if (string.IsNullOrEmpty(Mobileno))
            {
                return BadRequest("Mobileno should not be empty.");
            }
            if (string.IsNullOrEmpty(template))
            {
                return BadRequest("Template should not be empty.");
            }
           
            if (string.IsNullOrEmpty(otp))
            {
                return BadRequest("otp should not be empty.");
            }
            var response = await AktWhatsappotp(Mobileno, template, otp, groupcode, regno);

            if (response.IsSuccessStatusCode)
            {
                return Ok("SMS sent successfully.");
            }
            else
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                return Content(response.StatusCode, "Failed to send Sms: " + errorBody);
            }


        }

        private async Task<HttpResponseMessage> AktWhatsappotp(string Mobileno, string template, string otp = "", string groupcode = "", string regno = "")
        {
            string dbmobileno = Mobileno.StartsWith("91") ? Mobileno : "91" + Mobileno;

            string tokenQuery = "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPPTOKEN'";
            string accessToken = G_Obj.GetSqlValue(tokenQuery, G_Obj.Cn, null);

            string smsurlQuery = "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPPURL'";
            string url = G_Obj.GetSqlValue(smsurlQuery, G_Obj.Cn, null);

            string whatsappurl = url.Replace("<token>", accessToken);


            //if (!string.IsNullOrEmpty(otp))
            //{
            //    reqparams.Add(
            //}

            using (var client = new HttpClient())
            {
                var body = new
                {
                    to = dbmobileno,
                    type = "template",
                    template = new
                    {
                        language = new
                        {
                            policy = "deterministic",
                            code = "en"
                        },
                        name = template.ToLower(),
                        components = new object[]
                                {
                                    new
                                    {
                                         type = "body",
                                         parameters = new object[]
                                         {
                                               new
                                               {
                                                  type = "text",
                                                  text = otp
                                               },
                                               new
                                               {
                                                type= "text", 
                                                text= groupcode
                                               },
                                               new
                                               { 
                                               type= "text",
                                               text= regno
                                               }
                                         }
       
                                    },
                                    new
                                    {
                                        type = "button",
                                        sub_type = "url",
                                        index = "0",
                                        parameters = new object[]
                                        {
                                            new
                                            {
                                                type = "text",
                                                text = otp
                                            }
                                        }
                                    }
                                }
                    }
                };

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                return await client.PostAsync(whatsappurl, content);
            }
        }
        #endregion
    }
}