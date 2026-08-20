using ImageUploadAPI.Authentication;
using Microsoft.Ajax.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ResponseBase;
using Savings.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.UI.WebControls;
using static CommonSavings.Models.Modelclass;
using static System.Net.WebRequestMethods;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using HttpPostAttribute = System.Web.Http.HttpPostAttribute;
using RouteAttribute = System.Web.Http.RouteAttribute;
using RoutePrefixAttribute = System.Web.Http.RoutePrefixAttribute;

namespace CommonSavings.Controllers
{
    [RoutePrefix("UserMaster")]
    public class UsermasterController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        private GlobalMethods G_Obj = new GlobalMethods();
        private readonly HttpClient _httpClient;


        //Checked and Verified--JP
        #region Signup
        [HttpPost]
        [Route("Signup")]
        public async Task<int> Signup(UserSignupModel model)
        {
            try
            {
                string pname = SanitizeInput(model.Pname);
                string mobile = SanitizeInput(model.Mobile);
                string email = SanitizeInput(model.Email);
                string pwd = SanitizeInput(model.Pwd);
                pwd = G_Obj.Encrypt(pwd);

                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                string strSql = "INSERTUSERMASTER";
                var parameters = new SqlParameter[]
                    {
                      new SqlParameter("@COSTID", G_Obj.CnCostId),
                      new SqlParameter("@MOBILENO", mobile),
                      new SqlParameter("@EMAIL", email),
                      new SqlParameter("@PWD", pwd),
                      new SqlParameter("@PNAME", pname)
                    };
                G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, G_Obj.Tran);


                string strSql2 = "INSERTUSERDETAIL";
                var parameters1 = new SqlParameter[]
                    {
                      new SqlParameter("@COSTID", G_Obj.CnCostId),
                      new SqlParameter("@MOBILENO", mobile),
                      new SqlParameter("@EMAIL", email),
                      new SqlParameter("@PWD", pwd),
                      new SqlParameter("@PNAME", pname)
                    };
                G_Obj.GetSP_ExecSqlQry(strSql2, G_Obj.Cn, parameters1, G_Obj.Tran);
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


        public string SanitizeInput(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }
            return input.Replace("'", "''");
        }
        #endregion
        
        //Checked and Verified--JP
        //usermaster/Checkaccexists?Username=8925273326
        #region Checkaccexist
        [HttpGet]
        [Route("Checkaccexists")]
        public string CHECKACCEXISTS(string Username)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Username))
                    return "0";

                string query = $"SELECT MOBILENO FROM USERMASTER WHERE (MOBILENO ='{Username}' OR EMAIL = '{Username}') AND ISNULL(ACTIVE,'') = 'Y'";

                var result = G_Obj.GetSqlValue(query, G_Obj.Cn, null);

                return string.IsNullOrWhiteSpace(result?.ToString()) ? "0" : "1";

            }
            catch (Exception)
            {
                return "0";
            }
        }
        #endregion
        //Checked and Verified--JP
        //usermaster/Reset_or_StoreMPIN?mpin=1234&Mobileno=8838796158
        #region Reset_or_StoreMPIN
        [HttpPost]
        [Route("Reset_or_StoreMPIN")]
        public int Reset_or_StoreMPIN(string mpin, string Mobileno)
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                _stringBuilder.Clear();
                string updateSql = @"UPDATE USERMASTER SET MPIN =@MPIN WHERE MOBILENO = @Mobileno AND ISNULL(ACTIVE,'') = 'Y'";
                G_Obj._GetSqlValue(updateSql, G_Obj.Cn, G_Obj.Tran,
                  new SqlParameter("@MPIN", G_Obj.Encrypt(mpin)),
                  new SqlParameter("@Mobileno", Mobileno));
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
        #endregion


        //usermaster/OTPSIGNUP?Mobileno=7397783886&Emailid=giritechnologies@gmail.com&tempName=SMS_FORGET
        //Checked and Verified--JP
        #region OTPSIGNUP
        [HttpGet]
        [Route("OTPSIGNUP")]
        public async Task<string> GetOTPAsync(string Mobileno, string Emailid, string tempName)
        {
            try
            {
                string query = $"SELECT TEMPLATE_DESC FROM SMSTEMPLATE WHERE TEMPLATE_NAME = '{tempName}'";
                string templateMessage = G_Obj.GetSqlValue(query, G_Obj.Cn, null);
                //BALAGOPALAN
                //string broadcastqry = $"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPP_BROADCASTNAME'";
                //string broadcastname = G_Obj.GetSqlValue(broadcastqry, G_Obj.Cn, null);

                if (string.IsNullOrEmpty(templateMessage))
                    return "Error: Template not found.";
                (string smsResult, string generatedOtp) = await G_Obj.GenerateOTP(Mobileno, Emailid, templateMessage);
               //await SendWhatsappMsg(Mobileno, "sms_forget", broadcastname, generatedOtp);
                //await SendWhatsappMsgAKT(Mobileno, tempName, generatedOtp);
                //await SendWhatsappMsgMallika(Mobileno, generatedOtp);
                return generatedOtp;
            }
            catch (Exception Ex)
            {
                return Ex.Message.ToString();
            }
        }
        #endregion
        
        //usermaster/GetMPINlogin?UUID=QWERTY
        //Checked and Verified--JP
        #region GetMPINlogin
        [HttpGet]
        [Route("GetMPINlogin")]
        public IHttpActionResult GetMPINlogin(string UUID)
        {
            try
            {
                var query = new StringBuilder();
                query.AppendLine("SELECT A.MPIN AS MPIN,");
                query.AppendLine("B.PNAME AS USERNAME,");
                query.AppendLine("A.MOBILENO AS MOBILENO,");
                query.AppendLine("B.EMAILID AS EMAILID");
                query.AppendLine("FROM USERMASTER A");
                query.AppendLine("INNER JOIN USERDETAIL B ON A.MOBILENO = B.MOBILENO");
                query.AppendLine("WHERE B.UUID = @UUID");

                var parameters = new SqlParameter[]
                {
            new SqlParameter("@UUID", SqlDbType.VarChar) { Value = UUID }
                };

                var result = G_Obj._GetSqlValue(query.ToString(), G_Obj.Cn, G_Obj.Tran, parameters) as DataTable;

                if (result == null || result.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }

                var row = result.Rows[0];
                var response = new
                {
                    MPIN = G_Obj.Decrypt(row["MPIN"].ToString()),
                    Username = row["USERNAME"].ToString(),
                    Mobileno = row["MOBILENO"].ToString(),
                    Mail = row["EMAILID"].ToString()
                };

                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }


        #endregion

        //usermaster/GetMPINloginMob?Mobileno=6383549873
        #region GetMPINloginMob
        [HttpGet]
        [Route("GetMPINloginMob")]
        public IHttpActionResult GetMPINloginMob(string Mobileno)
        {
            try
            {
                var query = new StringBuilder();
                query.AppendLine("SELECT A.MPIN AS MPIN,");
                query.AppendLine("B.PNAME AS USERNAME,");
                query.AppendLine("A.MOBILENO AS MOBILENO,");
                query.AppendLine("B.EMAILID AS EMAILID");
                query.AppendLine("FROM USERMASTER A");
                query.AppendLine("INNER JOIN USERDETAIL B ON A.MOBILENO = B.MOBILENO");
                query.AppendLine("WHERE B.UMOBILENO = @MOBILENO");

                var parameters = new SqlParameter[]
                {
            new SqlParameter("@MOBILENO", SqlDbType.VarChar) { Value = Mobileno }
                };

                var result = G_Obj._GetSqlValue(query.ToString(), G_Obj.Cn, G_Obj.Tran, parameters) as DataTable;

                if (result == null || result.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }

                var row = result.Rows[0];
                var response = new
                {
                    MPIN = G_Obj.Decrypt(row["MPIN"].ToString()),
                    Username = row["USERNAME"].ToString(),
                    Mobileno = row["MOBILENO"].ToString(),
                    Mail = row["EMAILID"].ToString()
                };

                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion



        //Checked and Verified--JP
        //usermaster/Login?Username=8838796158&Pwd=123456
        #region Login
        [HttpGet]
        [Route("Login")]
        public int Login(string Username, string Pwd)
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Pwd))
            {
                return 0;
            }
            try
            {
                string query = $"SELECT PWD FROM USERMASTER  WHERE (MOBILENO = '{Username}' OR EMAIL = '{Username}') AND ISNULL(ACTIVE, '') = 'Y'";
                string result = G_Obj.GetSqlValue(query, G_Obj.Cn, G_Obj.Tran);
                if (result == null)
                    return 0;

                string encryptedPwd = Convert.ToString(result)?.Trim();

                if (string.IsNullOrWhiteSpace(encryptedPwd))
                    return 0;

                return G_Obj.Decrypt(encryptedPwd) == Pwd ? 1 : 0;
            }
            catch (Exception Ex)
            {
                return 0;
            }
        }
        #endregion



        //Checked and Verified--JP
        //usermaster/Forgot?Mobileno=9715166486&Pwd=123456
        #region Forgot_Password
        [HttpPost]
        [Route("Forgot")]
        public int Forgot(string Mobileno, string Pwd)
        {
            if (string.IsNullOrWhiteSpace(Mobileno) && string.IsNullOrWhiteSpace(Pwd))
            {
                return 0;
            }
            try
            {
                string encryptedPwd = G_Obj.Encrypt(Pwd);
                string updateQuery = @"UPDATE USERMASTER SET PWD = @Pwd WHERE MOBILENO = @Mobileno AND ISNULL(ACTIVE, '') = 'Y'";
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                G_Obj.ExecSqlQry(updateQuery, G_Obj.Cn, G_Obj.Tran,
                    new SqlParameter("@Pwd", encryptedPwd),
                    new SqlParameter("@Mobileno", Mobileno));

                G_Obj.Tran.Commit();

                return 1;
            }
            catch (Exception Ex)
            {
                if (G_Obj.Tran != null)
                {
                    G_Obj.Tran.Rollback();
                }

                G_Obj.LogError(Ex);
                return 0;
            }
        }
        #endregion


        //Checked and Verified--JP
        #region Update_UUID
        [HttpPost]
        [Route("UpdateUUID")]
        public int UpdateUUID([FromBody] UniqueId uniqueId, string Mobileno = "", string Emailid = "")
        {
            if (string.IsNullOrWhiteSpace(uniqueId?.UUID) || string.IsNullOrWhiteSpace(uniqueId?.TOKEN))
                return 0;

            if (string.IsNullOrWhiteSpace(Mobileno) && string.IsNullOrWhiteSpace(Emailid))
                return 0;

            try
            {
                using (SqlTransaction tran = G_Obj.Cn.BeginTransaction())
                {
                    string whereClause = string.IsNullOrEmpty(Mobileno) ? "EMAILID = @Contact" : "UMOBILENO = @Contact";

                    string updateQuery = $@"UPDATE USERDETAIL 
                                    SET UUID = @UUID, TOKEN = @TOKEN 
                                    WHERE {whereClause}";

                    G_Obj.ExecSqlQry(updateQuery, G_Obj.Cn, tran,
                        new SqlParameter("@UUID", uniqueId.UUID),
                        new SqlParameter("@TOKEN", uniqueId.TOKEN),
                        new SqlParameter("@Contact", string.IsNullOrEmpty(Mobileno) ? Emailid : Mobileno)
                    );

                    tran.Commit();
                    return 1;
                }
            }
            catch (Exception Ex)
            {
                G_Obj.LogError(Ex);
                G_Obj.Tran?.Rollback();
                return 0;
            }
        }
        #endregion


        //Checked and Verified--JP
        //usermaster/SCHEMESYNC?Mobileno=8838796158
        #region scheme_sync
        [HttpGet]
        [Route("SCHEMESYNC")]
        public string SCHEMESYNC(string Mobileno)
        {
            if (string.IsNullOrWhiteSpace(Mobileno))
                return "0";

            try
            {
                string checkUserQuery = $"SELECT MOBILENO FROM USERMASTER WHERE (MOBILENO = '{Mobileno}' OR EMAIL = '{Mobileno}') AND ISNULL(ACTIVE, '') = 'Y'";
                string userExists = G_Obj.GetSqlValue(checkUserQuery, G_Obj.Cn, null);

                if (userExists == null)
                    return "0";

                string schemeCountQuery = $"SELECT COUNT(*)  FROM SCHEMEMAST WHERE MOBILENO = '{Mobileno}' AND ISNULL(UMOBILENO, '') = '' AND ISNULL(ACTIVE, '') = ''AND ISNULL(DOCLOSE, '') = ''";

                int count = Convert.ToInt32(G_Obj.GetSqlValue(schemeCountQuery, G_Obj.Cn, null));

                if (count > 0)
                {
                    using (SqlTransaction tran = G_Obj.Cn.BeginTransaction())
                    {
                        try
                        {
                            string updateQuery = @"UPDATE SCHEMEMAST SET ACTIVE = 'N', UMOBILENO = @Mobile WHERE ISNULL(UMOBILENO, '') = ''
                            AND ISNULL(MOBILENO, '') = @Mobile AND ISNULL(ACTIVE, '') <> 'Y' AND ISNULL(DOCLOSE, '') = ''";
                            G_Obj.ExecSqlQry(updateQuery, G_Obj.Cn, tran,
                                new SqlParameter("@Mobile", Mobileno));

                            tran.Commit();
                        }
                        catch (Exception Ex)
                        {
                            G_Obj.LogError(Ex);
                            tran.Rollback();
                            return "0";
                        }
                    }
                }

                return "1";
            }
            catch (Exception Ex)
            {
                return "0";
            }
        }
        #endregion


        //Checked and Verified--JP
        //usermaster/GetUserDetails?mobileno=8838796158
        #region Get&updateUserDetails
        [HttpGet]
        [Route("GetUserDetails")]
        public IHttpActionResult GetUserDetails(string mobileno)
        {
            if (string.IsNullOrWhiteSpace(mobileno))
                return BadRequest("Mobile number or email is required.");

            try
            {
                string query = @"
        SELECT ISNULL(B.EMAIL, A.EMAILID) AS EMAILID, A.* FROM USERDETAIL A
        LEFT JOIN USERMASTER B ON A.UMOBILENO = B.MOBILENO
        WHERE (A.UMOBILENO = @Mobileno OR A.EMAILID = @Mobileno OR B.EMAIL = @Mobileno)";

                var param = new SqlParameter("@Mobileno", mobileno);

                var _result = G_Obj._GetSqlValue(query, G_Obj.Cn, null, param) as DataTable;

                if (_result == null || _result.Rows.Count == 0)
                    return BadRequest("User not found.");

                var response = _result.AsEnumerable().Select(row => new Userdet
                {
                    UMOBILENO = row["UMOBILENO"].ToString(),
                    PNAME = row["PNAME"].ToString(),
                    DOORNO = row["DOORNO"].ToString(),
                    ADDRESS1 = row["ADDRESS1"].ToString(),
                    ADDRESS2 = row["ADDRESS2"].ToString(),
                    AREA = row["AREA"].ToString(),
                    CITY = row["CITY"].ToString(),
                    STATE = row["STATE"].ToString(),
                    PINCODE = row["PINCODE"].ToString(),
                    EMAILID = row["EMAILID"].ToString(),
                    UUID = row["UUID"].ToString(),
                    COUNTRY = row["COUNTRY"].ToString(),
                }).ToList();

                return Ok(response);
            }
            catch (Exception Ex)
            {
                G_Obj.LogError(Ex);
                return BadRequest(Ex.Message);
            }
        }


        //Checked and Verified--JP
        [HttpPost]
        [Route("UpdateuserProfile")]
        public IHttpActionResult UpdateuserProfile([FromBody] Userdet Userdet)
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                string updateSql = @"UPDATE USERDETAIL SET PNAME =@Pname,UMOBILENO=@umobileno,DOORNO=@doorno,ADDRESS1=@address1,ADDRESS2=@address2,
                                     AREA=@area,CITY=@city,STATE=@state,PINCODE=@pincode,EMAILID=@emailid,country=@country WHERE MOBILENO = @umobileno ";
              
                G_Obj._GetSqlValue(updateSql, G_Obj.Cn, G_Obj.Tran,

                  new SqlParameter("@Pname", Userdet.PNAME),
                  new SqlParameter("@umobileno", Userdet.UMOBILENO),
                  new SqlParameter("@doorno", Userdet.DOORNO),
                  new SqlParameter("@address1", Userdet.ADDRESS1),
                  new SqlParameter("@address2", Userdet.ADDRESS2),
                  new SqlParameter("@area", Userdet.AREA),
                  new SqlParameter("@city", Userdet.CITY),
                  new SqlParameter("@state", Userdet.STATE),
                  new SqlParameter("@pincode", Userdet.PINCODE),
                  new SqlParameter("@emailid", Userdet.EMAILID),
                  new SqlParameter("@country", Userdet.COUNTRY));
                string updateSql1 = @"UPDATE USERMASTER SET EMAIL=@emailid WHERE MOBILENO = @umobileno ";
                G_Obj._GetSqlValue(updateSql1, G_Obj.Cn, G_Obj.Tran,
                    new SqlParameter("@Pname", Userdet.PNAME),
                  new SqlParameter("@umobileno", Userdet.UMOBILENO),
                  new SqlParameter("@doorno", Userdet.DOORNO),
                  new SqlParameter("@address1", Userdet.ADDRESS1),
                  new SqlParameter("@address2", Userdet.ADDRESS2),
                  new SqlParameter("@area", Userdet.AREA),
                  new SqlParameter("@city", Userdet.CITY),
                  new SqlParameter("@state", Userdet.STATE),
                  new SqlParameter("@pincode", Userdet.PINCODE),
                  new SqlParameter("@emailid", Userdet.EMAILID),
                  new SqlParameter("@country", Userdet.COUNTRY));
                G_Obj.Tran.Commit();
                return Ok("Updated Successfully");
            }
            catch (Exception Ex)
            {
                if (G_Obj.Tran != null)
                {
                    G_Obj.Tran.Rollback();
                }
                return BadRequest(Ex.InnerException.Message);
            }
        }

        #endregion
        #region GETCUSTBANKDETAILS
        [HttpGet]
        [Route("GetCustbankDet")]
        public IHttpActionResult GetCustbankDet(string mobileno)
        {
            if (string.IsNullOrWhiteSpace(mobileno))
                return BadRequest("Mobile number or email is required.");

            try
            {
                string query = @"
                SELECT TOP 1 PNAME,BANKNAME,BRANCHNAME,IFSCCODE,ACCOUNTNUMBER,
                * FROM PERSONALINFO  WHERE MOBILE=@Mobileno 
                AND ISNULL(IFSCCODE,'')<>''";

                var param = new SqlParameter("@Mobileno", mobileno);

                var _result = G_Obj._GetSqlValue(query, G_Obj.Cn, null, param) as DataTable;

                if (_result == null || _result.Rows.Count == 0)
                    return BadRequest("User not found.");

                var response = _result.AsEnumerable().Select(row => new BankDet
                {
                    PNAME = row["PNAME"].ToString(),
                    BANKNAME = row["BANKNAME"].ToString(),
                    BRANCHNAME = row["BRANCHNAME"].ToString(),
                    IFSCCODE = row["IFSCCODE"].ToString(),
                    ACCOUNTNUMBER = row["ACCOUNTNUMBER"].ToString(),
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
        //usermaster/Getcontent?content=ABOUT
        #region Getcontent
        [HttpGet]
        [Route("Getcontent")]
        public IHttpActionResult Getcontent(string content, string schemeid = "", string lang_type = "")
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                return BadRequest("Content is required.");
            }

            try
            {
                string query = @"SELECT CTLTYPE,TERMS,DISPLAY,TERMNAME,TERMSHEAD,SCHEMEID FROM TERMSANDCONDITIONS WHERE TERMNAME = @Content";

                if (!string.IsNullOrEmpty(schemeid))
                {
                    query += " AND ',' + SCHEMEID + ',' LIKE '%,' + @SchemeId + ',%'";
                }
                if (!string.IsNullOrEmpty(lang_type))
                {
                    query += " AND LANG_TYPE = @lang_type";
                }
                query += " ORDER BY DISPLAY ASC";
                var parameters = new List<SqlParameter>
        {
            new SqlParameter("@Content", content)
        };

                if (!string.IsNullOrEmpty(schemeid))
                {
                    parameters.Add(new SqlParameter("@SchemeId", schemeid));
                }
                if (!string.IsNullOrEmpty(lang_type))
                {
                    parameters.Add(new SqlParameter("@lang_type", lang_type));
                }

                var result = G_Obj._GetSqlValue(query, G_Obj.Cn, null, parameters.ToArray()) as DataTable;


                if (result == null || result.Rows.Count == 0)
                {
                    return BadRequest();
                }

                var response = result.AsEnumerable().Select(row => new getterms
                {
                    terms = row.Field<string>("TERMS"),
                    displayorder = row.Field<int>("DISPLAY"),
                    metaltype = row.Field<string>("CTLTYPE"),
                    termname = row.Field<string>("TERMNAME"),
                    termhead = row.Field<string>("TERMSHEAD"),
                    schemeid = row.Field<string>("SCHEMEID")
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


        //NOT Checked --JP
        #region PostFeedback

        [HttpPost]
        [Route("POSTFEEDBACK")]
        public async Task<int> PostFeedback([FromBody] FEEDBACK fEEDBACK)
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                string strSql = "SP_INSERTFEEDBACK ";
                SqlParameter[] parameters =
                {
                new SqlParameter("@MOBILENO", fEEDBACK.MOBILE),
                new SqlParameter("@SUB", fEEDBACK.SUB),
                new SqlParameter("@MESSAGE", (object)fEEDBACK.MESSAGE ?? ""),
                new SqlParameter("@SYSTEMID", (object)fEEDBACK.SYSTEMID ?? ""),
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
        #endregion


        //Checked and Verified--JP
        //usermaster/Getimages?code=CAROUSEL
        #region Getimages
        [HttpGet]
        [Route("Getimages")]
        public IHttpActionResult Getimages(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return BadRequest("Code is required.");
            }

            try
            {
                string query = @"
            SELECT TITLE, DESCRIPTION, IMAGEPATH, CODE, ROWID 
            FROM IMAGEDETAILS 
            WHERE CODE = @code 
            ORDER BY ROWID ASC";

                var result = G_Obj._GetSqlValue(query, G_Obj.Cn, null,
                    new SqlParameter("@code", code)) as DataTable;

                if (result == null || result.Rows.Count == 0)
                {
                    return BadRequest("Data is empty.");
                }

                var response = result.AsEnumerable().Select(row => new _Getimages
                {
                    title = row.Field<string>("TITLE"),
                    description = row.Field<string>("DESCRIPTION"),
                    imagepath = row.Field<string>("IMAGEPATH"),
                    code = row.Field<string>("CODE"),
                    rowid = row.Field<int>("ROWID")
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



        //--NOT checked--JP
        #region PostMObDet

        [HttpPost]
        [Route("PostUserMobDet")]
        public IHttpActionResult PostUserMobDet([FromBody] Usermobdet usermobdet)
        {
            try
            {
                if (usermobdet == null)
                {
                    return BadRequest("userdet should not be empty");
                }
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                string strSql = "INSERTUSERMOBDET";
                SqlParameter[] parameters =
                {
                new SqlParameter("@DEVICEID", usermobdet.Deviceid),
                new SqlParameter("@TOKEN", usermobdet.token),
                new SqlParameter("@SYSTEMID", usermobdet.systemid),
                };
                G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, G_Obj.Tran);
                G_Obj.Tran.Commit();
                return Ok("INserted Successfully");
            }

            catch (Exception Ex)
            {
                if (G_Obj.Tran != null)
                {
                    G_Obj.Tran.Rollback();
                }
                return Content(System.Net.HttpStatusCode.BadRequest, Ex.InnerException.Message);
            }
        }
        #endregion


        //#region GetConnectionIP
        //[HttpGet]
        //[Route("GetConnectionIP")]
        //public IHttpActionResult GetConnectionIP()
        //{
        //    try
        //    {
        //        string query = @"
        //    SELECT TITLE, DESCRIPTION, IMAGEPATH, CODE, ROWID 
        //    FROM IMAGEDETAILS 
        //    WHERE CODE = @code 
        //    ORDER BY ROWID ASC";

        //        var result = G_Obj._GetSqlValue(query, G_Obj.Cn, null)as DataTable;
        //        if (result == null || result.Rows.Count == 0)
        //        {
        //            return BadRequest("Data is empty.");
        //        }
        //        var response = result.AsEnumerable().Select(row => new _Getimages
        //        {
        //            title = row.Field<string>("TITLE"),
        //            description = row.Field<string>("DESCRIPTION"),
        //            imagepath = row.Field<string>("IMAGEPATH"),
        //            code = row.Field<string>("CODE"),
        //            rowid = row.Field<int>("ROWID")
        //        }).ToList();
        //        return Ok(response);
        //    }
        //    catch (Exception Ex)
        //    {
        //        G_Obj.LogError(Ex);
        //        return BadRequest(Ex.Message);
        //    }
        //}
        //#endregion



        //Checked and Verified--JP
        //  
        #region GetImageurl
        [HttpGet]
        [Route("GetImageurl")]
        public IHttpActionResult GetImageurl(string code)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                    return BadRequest("Code cannot be empty.");

                //var imageUrls = new List<string>();
                List<ImageWithDescription> imageList = new List<ImageWithDescription>();
                string ftpPathRaw = G_Obj.GetSoftControl("AWS_IMAGEPATH");
                string ftpPath = !string.IsNullOrEmpty(ftpPathRaw) ? ftpPathRaw.Trim('/') : string.Empty;

                string ftpUrlRaw = G_Obj.GetSoftControl("AWS_IMAGEURL");
                string ftpUrl = !string.IsNullOrEmpty(ftpUrlRaw) ? ftpUrlRaw.TrimEnd('/') : string.Empty;


                string description = "";
                string imageUrl = "";
                _stringBuilder.Clear();
                _stringBuilder.AppendLine($"SELECT DESCRIPTION FROM TEMPLATE WHERE NAME = '{code}'");
                description = G_Obj.GetSqlValue(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran).ToString();

                string imagePathString = G_Obj.gettmpurl(code);
                if (!string.IsNullOrEmpty(imagePathString))
                {
                    var imagePaths = imagePathString
                        .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(path => path.Trim())
                        .Where(path => !string.IsNullOrEmpty(path))
                        .ToList();
                    var img_description = string.IsNullOrEmpty(description)
                        ? new List<string>()
                        : description.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(desc => desc.Trim())
                        .ToList();
                    //foreach (var imagePath in imagePaths)
                    //{
                    //    string trimmedPath = imagePath.Trim('/');
                    //    string imageUrl = $"{ftpUrl}/{ftpPath}/{trimmedPath}";
                    //    imageList.Add(new ImageWithDescription
                    //    {
                    //        Url = imageUrl,
                    //        Description = description
                    //    });
                    //}
                    for (int i = 0; i < imagePaths.Count; i++)
                    {
                        string trimmedPath = imagePaths[i].Trim('/');
                        if (!string.IsNullOrEmpty(ftpUrl) && (!string.IsNullOrEmpty(ftpPath)))
                        {
                            imageUrl = $"{ftpUrl}/{ftpPath}/{trimmedPath}";
                        }
                        else { imageUrl = $"{trimmedPath}"; }

                        string desc = i < img_description.Count
                        ? img_description[i]
                        : "";
                        imageList.Add(new ImageWithDescription
                        {
                            Url = imageUrl,
                            Description = desc
                        });

                    }
                }

                return Ok(imageList);
            }
            catch (Exception ex)
            {
                G_Obj.LogError(ex);
                return InternalServerError(ex);
            }
        }

        public class ImageWithDescription
        {
            public string Url { get; set; }
            public string Description { get; set; }
        }

        #endregion
        //usermaster/WHatsappotp?Mobileno=&temp_name=&broadname=&otp
        //BALAGOPLAN WHATSAPP
        #region WHATSAPPOTP
        [HttpGet]
        [Route("SendWhatsappMsg")]
        public async Task<IHttpActionResult> SendWhatsappMsg(string Mobileno, string temp_name, string broad_name, string otp)
        {

            if (string.IsNullOrEmpty(Mobileno))
            {
                return BadRequest("Mobileno should not be empty.");
            }
            if (string.IsNullOrEmpty(temp_name))
            {
                return BadRequest("Tenplate should not be empty.");
            }
            if (string.IsNullOrEmpty(otp))
            {
                return BadRequest("OTP should not be empty.");
            }

            var response = await TriggerWhatsappMsg(Mobileno, temp_name, broad_name, otp);
            if (response.IsSuccessStatusCode)
            {
                return Ok("OTP sent successfully.");
            }
            else
            {
                return Content(response.StatusCode, "Failed to send OTP.");
            }
        }


        [HttpPost]
        [Route("WHATSAPPOTP")]
        public async Task<HttpResponseMessage> TriggerWhatsappMsg(string Mobileno, string temp_name, string broad_name, string otp)
        {

            string dbmobileno = Mobileno.StartsWith("91") ? Mobileno : "91" + Mobileno;
            string tokenQuery = $"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPP_TOKEN'";
            string accessToken = G_Obj.GetSqlValue(tokenQuery, G_Obj.Cn, null);

            string tenantIdQry = $"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPP_TENANTID'";
            string tenantId = G_Obj.GetSqlValue(tenantIdQry, G_Obj.Cn, null);

            string ChennelQry = $"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = 'WHATSAPP_CHANNEL_NO'";
            string ChannelNo = G_Obj.GetSqlValue(ChennelQry, G_Obj.Cn, null);

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var url = $"https://live-mt-server.wati.io/{tenantId}/api/v2/sendTemplateMessage?whatsappNumber={dbmobileno}&tenantId={tenantId}";
                var body = new
                {
                    template_name = $"{temp_name}",
                    broadcast_name = $"{broad_name}",
                    parameters = new[]
                     {
                     new
                     {
                         name = "1",
                         value = $"{otp}"
                     }
                 },
                    channel_number = $"{ChannelNo}"
                };

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                return await client.PostAsync(url, content);
            }
        }
        #endregion
        //Usermaster/SendWhatsappMsgAkt?Mobileno=6383549873&template=temp_newjoin
        #region Whatsappakt

        [HttpPost]
        [Route("SendWhatsappMsgAkt")]
        public async Task<IHttpActionResult> SendWhatsappMsgAKT([FromUri] string Mobileno, [FromUri] string template,string otp="", [FromBody] List<dynamic> reqparams =null)
        {
            if (string.IsNullOrEmpty(Mobileno))
            {
                return BadRequest("Mobileno should not be empty.");
            }
            if (string.IsNullOrEmpty(template))
            {
                return BadRequest("Template should not be empty.");
            }
            if (reqparams == null)
            {
                reqparams = new List<dynamic>(); // allow templates with no variables
            }
            if (!string.IsNullOrEmpty(otp))
            {
                var response = await AktWhatsappotp(Mobileno, template, otp);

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
            else
            {
                var response = await AktWhatsapp(Mobileno, template, otp, reqparams);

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
               
        }

        private async Task<HttpResponseMessage> AktWhatsapp(string Mobileno, string template,string otp="", List<dynamic> reqparams = null)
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
                        name = template,
                        components = new[]
                        {
                    new
                    {
                        type = "body",
                        parameters = reqparams
                    }
                }
                    }
                };

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                return await client.PostAsync(whatsappurl, content);
            }
        }
        private async Task<HttpResponseMessage> AktWhatsappotp(string Mobileno, string template, string otp = "")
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

        //Usermaster/SendWhatsappMsgMallika?Mobileno=6383549873&otp=123456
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
                    templateName = "otpapp",
                    copyCodeParam = $"{otp}"

                };

                var json = JsonConvert.SerializeObject(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                return await client.PostAsync(url, content);
            }
        }
        #endregion

    }


}

