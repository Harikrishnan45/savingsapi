using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Models;
using static CommonSavings.Models.Modelclass;
using System.Collections.Generic;


namespace CommonSavings.Controllers
{
    [RoutePrefix("JoinScheme")]
    public class JoinSchemeController : ApiController
    {   
        StringBuilder _stringBuilder = new StringBuilder();
        public GlobalMethods G_Obj = new GlobalMethods();

        public readonly HttpClient _httpClient;
        private readonly FtpService _ftpService;

        public JoinSchemeController()
        {
            string ftpserver = G_Obj.GetSqlValue($"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID='FTP_SERVER'",G_Obj.Cn,null);
            string ftp_username = G_Obj.GetSqlValue($"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID='FTP_USERNAME'", G_Obj.Cn, null);
            string ftp_pwd = G_Obj.GetSqlValue($"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID='FTP_PWD'", G_Obj.Cn, null);
            _ftpService = new FtpService(ftpserver, ftp_username, ftp_pwd);
        }

        //Checked and Verified--JP
        //Joinscheme/GetLiveSchemes
        #region Loadliveschemes
        [HttpGet]
        [Route("GetLiveSchemes")]
        public IHttpActionResult GetLiveSchemes(string costid = "",string metaltype="" )
        {
            try
            {
                string strSql = "JOINSCHEME_GETSCHEMES";
                SqlParameter[] parameters = null;
                if (!string.IsNullOrEmpty(costid)|| !string.IsNullOrEmpty(metaltype))
                {
                    parameters = new SqlParameter[]
                    {
                    new SqlParameter("@COSTID", costid),
                    //new SqlParameter("@METALTYPE", metaltype)
                    //new SqlParameter("@METALID", metaltype) //VBJ

                    };
                }


                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Schemes not Found.");
                }
                var liveSchemesList = dataTable.AsEnumerable().Select(row => new Schemes
                {
                    SCHEMEID = Convert.ToString(row["SCHEMEID"]),
                    SCHEMENAME = Convert.ToString(row["SCHEMENAME"]),
                    INSTALMENT = Convert.ToString(row["INSTALMENT"]),
                    WEIGHTLEDGER = Convert.ToString(row["WEIGHTLEDGER"]),
                    MAXINSPERMONTH = Convert.ToString(row["MAXINSPERMONTH"]),
                    METALTYPE = Convert.ToString(row["METALTYPE"]),
                    GIFTMININS = Convert.ToString(row["GIFTMININS"]),
                    FREEINS = Convert.ToString(row["FREEINS"]),
                    FREEINSNO = Convert.ToString(row["FREEINSNO"]),
                    FREEINSCODE = Convert.ToString(row["FREEINSCODE"]),
                    SCHEMETYPE = Convert.ToString(row["SCHEMETYPE"]),
                    MAXAMTPERINS = Convert.ToString(row["MAXAMTPERINS"]),
                    FIXEDINS = Convert.ToString(row["FIXEDINS"]),
                    VARIABLEINS = Convert.ToString(row["VARIABLEINS"]),
                    MULTIPLEAMT = Convert.ToString(row["MULTIPLEAMT"]),
                    //======================== AKT =========================//
                    //DESCRIPTION = Convert.ToString(row["DESCRIPTION"]),
                    //IMAGES = Convert.ToString(row["IMAGES"])
                }).ToList();

                return Ok(liveSchemesList);
            }
            catch (SqlException sqlEx)
            {
                return BadRequest(sqlEx.Message);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion


        //Checked and Verified--JP
        //Joinscheme/BindIdproof
        #region BindIdproof
        [HttpGet] 
        [Route("BindIdproof")]
        public IHttpActionResult BindidProof()
        {  
            try
            {
                _stringBuilder.AppendLine($"SELECT ID,NAME,DISPORDER FROM IDPROOF WHERE ACTIVE='Y' ORDER BY DISPORDER ASC");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new idproof
                {
                    id = row["ID"].ToString(),
                    Name = row["NAME"].ToString(),
                    display = row["DISPORDER"].ToString()
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion


        //Checked and Verified--JP
        //Joinscheme/GetCostcentre
        #region GetCostcentre  
        [HttpGet]
        [Route("GetCostcentre")]
        public IHttpActionResult GetCostcentre()
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT COSTID,COSTNAME,COMPANYID,APPID,SECRETKEY FROM COSTCENTRE WHERE ACTIVE='Y' ORDER BY DISPORDER ASC");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new costcentre
                {
                    costid = row["COSTID"].ToString(),
                    costname = row["COSTNAME"].ToString(),
                    companyid = row["COMPANYID"].ToString(),
                    pgappid = row["APPID"].ToString(),
                    pgsecretkey = row["SECRETKEY"].ToString()
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion



        //Checked and Verified--JP
        //Joinscheme/GetEMPdet
        #region GetEMPdet   
        [HttpGet]
        [Route("GetEMPdet")]
        public IHttpActionResult GetEMPdet()
        {
            try
            {
                //_stringBuilder.AppendLine($"SELECT EMPID,EMPNAME FROM EMPNAME WHERE ACTIVE='Y' ORDER BY EMPID ");
                _stringBuilder.AppendLine($"SELECT EMPID,EMPNAME FROM EMPMASTER WHERE ACTIVE='Y' ORDER BY EMPID ");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new empdet
                {
                    empid = row["EMPID"].ToString(),
                    empname = row["EMPNAME"].ToString()
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion


        //Checked and Verified--JP
        //Joinscheme/GETEMPNAME
        #region GETEMPNAME   
        [HttpGet]
        [Route("GETEMPNAME")]
        public IHttpActionResult GETEMPNAME(int empid)
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT EMPNAME FROM EMPNAME WHERE EMPID='{empid}' AND ACTIVE='Y' ORDER BY EMPID ");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new empdet
                {
                    empname = row["EMPNAME"].ToString()
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }


        #endregion

        //Checked and Verified--JP
        #region postimage
        [HttpPost]
        [Route("Convert2Image")]
        public async Task<IHttpActionResult> ConvertToImage([FromBody] List<binarydata> requests)
        {
            try
            {
                foreach (var request in requests)
                {
                    byte[] imageBytes = Convert.FromBase64String(request.imagebytes);

                    using (var imageStream = new MemoryStream(imageBytes))

                    using (var bitmap = new Bitmap(imageStream))
                    {
                        var tempDirectory = Path.GetTempPath();
                        var newFilePath = Path.Combine(tempDirectory, $"{request.imagename}{DateTime.Now.Ticks}.png");
                        var newimgname = $"{request.imagename}{DateTime.Now.Ticks}.png";

                        if (!Directory.Exists(tempDirectory))
                        {
                            return BadRequest("Temporary directory does not exist or is inaccessible.");
                        }

                        try
                        {
                            bitmap.Save(newFilePath, ImageFormat.Png);

                            bool uploadSuccess = await _ftpService.TempUploadFileAsync(newFilePath);

                            if (uploadSuccess)
                            {
                                //string baseImageUrl = G_Obj.GetSoftControl("FTPIMAGE_URL");
                                //string imagePath = G_Obj.GetSoftControl("FTPIMAGE_PATH");
                                // string imageurl = $"{baseImageUrl}{imagePath}{newimgname}";

                                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                                try
                                {
                                    if (request.imagetype.ToUpper() == "IDPROOF")
                                        _stringBuilder.AppendLine($"UPDATE PERSONALINFO SET PHOTO_PROOF = '{newimgname}' WHERE PERSONALID = '{request.personalid}'");
                                    else if(request.imagetype.ToUpper() == "PANCARD")
                                        _stringBuilder.AppendLine($"UPDATE PERSONALINFO SET PHOTO_PROOF2 = '{newimgname}' WHERE PERSONALID = '{request.personalid}'");
                                    else
                                        _stringBuilder.AppendLine($"UPDATE PERSONALINFO SET SIGNATUREPATH = '{newimgname}' WHERE PERSONALID = '{request.personalid}'");
                                    G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                                    G_Obj.Tran.Commit();
                                }
                                catch (Exception dbEx)
                                {
                                    G_Obj.Tran.Rollback();
                                    return BadRequest($"Error updating the database: {dbEx.Message}");
                                }
                                File.Delete(newFilePath);
                                return Content(System.Net.HttpStatusCode.OK, "updated");
                            }
                            else
                            {
                                return BadRequest("Failed to upload image to FTP.");
                            }
                        }
                        catch (Exception Ex)
                        {
                            return BadRequest($"Error saving image: {Ex.Message}");
                        }
                    }
                }

                return Ok(); 
            }
            catch (FormatException Ex)
            {
                return BadRequest("Error: Invalid Base64 string format. " + Ex.Message);
            }
            catch (UnauthorizedAccessException Ex)
            {
                return BadRequest("Access to the path is denied. " + Ex.Message);
            }
            catch (Exception Ex)
            {
                return InternalServerError(new Exception("An unexpected error occurred.", Ex));
            }  
        }
        #endregion
        public string GenerateHMAC(string data, string key)
        {
            using (var hmac = new System.Security.Cryptography.HMACSHA256(
                System.Text.Encoding.UTF8.GetBytes(key)))
            {
                var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(data));
                return Convert.ToBase64String(hash);
            }
        }
        //Checked and Verified--JP
        #region PostSchemePG
        [HttpPost]
        [Route("PostSchemePG")]
        public IHttpActionResult PostSchemePG([FromBody] Schemepg Scheme)
        {
            string Tranid = "";
            var Tran = G_Obj.Cn.BeginTransaction();
            try   
            {
                decimal amount = Scheme.AMOUNT;

                // 🔒 TAMPER CHECK (HMAC)
                string data = Scheme.UMOBILENO + Scheme.SCHEME + Scheme.AMOUNT;
                string expectedHash = GenerateHMAC(data, "HEllo");
                if (Scheme.SIGNATURE != expectedHash)
                {
                    return BadRequest("Amount tampering detected");
                }

                string strSql = "INSERTSCHEMEPG ";
                SqlParameter[] parameters =
                {
                new SqlParameter("@GROUPCODE", Scheme.GROUPCODE),
                new SqlParameter("@REGNO", Scheme.REGNO),
                new SqlParameter("@INSTALLMENT", Scheme.INSTALLMENT),
                new SqlParameter("@AMOUNT", Scheme.AMOUNT),
                new SqlParameter("@WEIGHT", Scheme.WEIGHT),
                new SqlParameter("@RATE", Scheme.RATE),
                new SqlParameter("@SYSTEMID", string.IsNullOrEmpty(Scheme.SYSTEMID) ?(object) DBNull.Value : Scheme.SYSTEMID),
                new SqlParameter("@UMOBILENO", Scheme.UMOBILENO),
                new SqlParameter("@SCHEME", Scheme.SCHEME),
                new SqlParameter("@PNAME", Scheme.PNAME),
                new SqlParameter("@DOORNO", Scheme.DOORNO),
                new SqlParameter("@ADDRESS1", Scheme.ADDRESS1),
                new SqlParameter("@ADDRESS2", Scheme.ADDRESS2),
                new SqlParameter("@AREA", Scheme.AREA),
                new SqlParameter("@CITY", Scheme.CITY),
                new SqlParameter("@STATE", Scheme.STATE),  
                new SqlParameter("@PINCODE", Scheme.PINCODE),
                new SqlParameter("@MOBILE", Scheme.MOBILE),
                new SqlParameter("@EMAIL",Scheme.EMAIL),
                new SqlParameter("@IDPROOF", Scheme.IDPROOF),
                new SqlParameter("@IDPROOFNO", Scheme.IDPROOFNO),
                new SqlParameter("@IDPROOFNO2", Scheme.IDPROOFNO2),
                new SqlParameter("@BANKNAME",string.IsNullOrEmpty(Scheme.BANKNAME) ? "" : Scheme.BANKNAME),
                new SqlParameter("@BRANCHNAME", string.IsNullOrEmpty(Scheme.BRANCHNAME) ? "" : Scheme.BRANCHNAME),
                new SqlParameter("@IFSCCODE", string.IsNullOrEmpty(Scheme.IFSCCODE) ? "" : Scheme.IFSCCODE),
                new SqlParameter("@ACCOUNTNUMBER", string.IsNullOrEmpty(Scheme.ACCOUNTNUMBER) ?"" : Scheme.ACCOUNTNUMBER),
                new SqlParameter("@COMPANYID", string.IsNullOrEmpty(Scheme.COMPANYID) ?"" : Scheme.COMPANYID),
                new SqlParameter("@APPVERSION", string.IsNullOrEmpty(Scheme.APPVERSION) ?"" : Scheme.APPVERSION),
                new SqlParameter("@EMPID", string.IsNullOrEmpty(Scheme.EMPID) ?"" : Scheme.EMPID),
                new SqlParameter("@COSTID", string.IsNullOrEmpty(Scheme.COSTID) ?"" : Scheme.COSTID),
                new SqlParameter("@METALTYPE", string.IsNullOrEmpty(Scheme.METALTYPE) ?"" : Scheme.METALTYPE),
                //new SqlParameter("@PGTYPE", string.IsNullOrEmpty(Scheme.PGTYPE) ?"" : Scheme.PGTYPE),
                //ARASAPPA
                //new SqlParameter("@NOMINEE", string.IsNullOrEmpty(Scheme.NOMINEE) ?"" : Scheme.NOMINEE),
                //new SqlParameter("@NOMINEERELATION", string.IsNullOrEmpty(Scheme.NOMINEERELATION) ?"" : Scheme.NOMINEERELATION),
                //VASAVI
                //new SqlParameter("@NOMENI", string.IsNullOrEmpty(Scheme.NOMINEE) ?"" : Scheme.NOMINEE),
                //new SqlParameter("@NOMINEMOBILE", string.IsNullOrEmpty(Scheme.NOMINEEMOBILE) ?"" : Scheme.NOMINEEMOBILE),
                //new SqlParameter("@NOMINEMAIL", string.IsNullOrEmpty(Scheme.NOMINEEEMAIL) ?"" : Scheme.NOMINEEEMAIL),
                //new SqlParameter("@PREFEREDLOCATION", string.IsNullOrEmpty(Scheme.PREFEREDLOCATION) ?"" : Scheme.PREFEREDLOCATION),
                //new SqlParameter("@PERSONALID", string.IsNullOrEmpty(Scheme.PERSONALID) ?"" : Scheme.PERSONALID),
                };
                DataTable traniddt = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, Tran);
                var row = traniddt.Rows[0];
                Tranid = row["TRANID"].ToString();
                Tran.Commit();
                return Ok(Tranid);
            }

            catch (SqlException ex)
            {
                if (Tran != null)
                {
                    Tran.Rollback();
                }
                return BadRequest(ex.Message);
            }
        }
        #endregion

        //Checked and Verified--JP         
        #region PostSchemePG1
        [HttpPost]
        [Route("PostSchemePG1")]
        public IHttpActionResult PostSchemePG([FromBody] Schemepg Scheme, string flag = "")
        {
            string Tranid = "";
            if (!string.IsNullOrEmpty(flag)) //if flag is passed then DIGIGOLD Applies
            {
                const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                var random = new Random(Guid.NewGuid().GetHashCode());
                Scheme.GROUPCODE = new string(Enumerable.Repeat(chars, 3)
                    .Select(s => s[random.Next(s.Length)]).ToArray());

                Scheme.REGNO = random.Next(1, 1000);
                //Scheme.INSTALLMENT = 0;
            }
            var Tran = G_Obj.Cn.BeginTransaction();
            try
            {
                string strSql = "INSERTSCHEMEPG ";
                SqlParameter[] parameters =
                {
        new SqlParameter("@GROUPCODE", Scheme.GROUPCODE),
        new SqlParameter("@REGNO", Scheme.REGNO),
        new SqlParameter("@INSTALLMENT", Scheme.INSTALLMENT),
        new SqlParameter("@AMOUNT", Scheme.AMOUNT),
        new SqlParameter("@WEIGHT", Scheme.WEIGHT),
        new SqlParameter("@RATE", Scheme.RATE),
        new SqlParameter("@SYSTEMID", string.IsNullOrEmpty(Scheme.SYSTEMID) ?(object) DBNull.Value : Scheme.SYSTEMID),
        new SqlParameter("@UMOBILENO", Scheme.UMOBILENO),
        new SqlParameter("@SCHEME", Scheme.SCHEME),
        new SqlParameter("@PNAME", Scheme.PNAME),
        new SqlParameter("@DOORNO", Scheme.DOORNO),
        new SqlParameter("@ADDRESS1", Scheme.ADDRESS1),
        new SqlParameter("@ADDRESS2", Scheme.ADDRESS2),
        new SqlParameter("@AREA", Scheme.AREA),
        new SqlParameter("@CITY", Scheme.CITY),
        new SqlParameter("@STATE", Scheme.STATE),
        new SqlParameter("@PINCODE", Scheme.PINCODE),
        new SqlParameter("@MOBILE", Scheme.MOBILE),
        new SqlParameter("@EMAIL",Scheme.EMAIL),
        new SqlParameter("@IDPROOF", Scheme.IDPROOF),
        new SqlParameter("@IDPROOFNO", Scheme.IDPROOFNO),
        new SqlParameter("@IDPROOFNO2", Scheme.IDPROOFNO2),
        new SqlParameter("@BANKNAME",string.IsNullOrEmpty(Scheme.BANKNAME) ? "" : Scheme.BANKNAME),
        new SqlParameter("@BRANCHNAME", string.IsNullOrEmpty(Scheme.BRANCHNAME) ? "" : Scheme.BRANCHNAME),
        new SqlParameter("@IFSCCODE", string.IsNullOrEmpty(Scheme.IFSCCODE) ? "" : Scheme.IFSCCODE),
        new SqlParameter("@ACCOUNTNUMBER", string.IsNullOrEmpty(Scheme.ACCOUNTNUMBER) ?"" : Scheme.ACCOUNTNUMBER),
        new SqlParameter("@COMPANYID", string.IsNullOrEmpty(Scheme.COMPANYID) ?"" : Scheme.COMPANYID),
        new SqlParameter("@APPVERSION", string.IsNullOrEmpty(Scheme.APPVERSION) ?"" : Scheme.APPVERSION),
        new SqlParameter("@EMPID", string.IsNullOrEmpty(Scheme.EMPID) ?"" : Scheme.EMPID),
        new SqlParameter("@COSTID", string.IsNullOrEmpty(Scheme.COSTID) ?"" : Scheme.COSTID),
        new SqlParameter("@METALTYPE", string.IsNullOrEmpty(Scheme.METALTYPE) ?"" : Scheme.METALTYPE),
        };
                DataTable traniddt = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, Tran);
                var row = traniddt.Rows[0];
                Tranid = row["TRANID"].ToString();
                Tran.Commit();
                return Ok(Tranid);
            }

            catch (SqlException ex)
            {
                if (Tran != null)
                {
                    Tran.Rollback();
                }
                return BadRequest(ex.Message);
            }
        }
        #endregion

        //Checked and Verified--JP --not used currently in app
        #region PostnewjoinApproveDet
        [HttpPost]
        [Route("Postnewjoinhold")]
        public async Task<string>  Postnewjoinhold([FromBody] postdetapprove postdetapprove)
        {
            string ROWID = "";
            var Tran = G_Obj.Cn.BeginTransaction();
            try
            {
                string strSql = "INSERTPERSONALINFOAPPROVAL ";
                SqlParameter[] parameters =
                {
                new SqlParameter("@COSTID", postdetapprove.COSTID),
                new SqlParameter("@TITLE", postdetapprove.TITLE),
                new SqlParameter("@INITIAL", postdetapprove.INITIAL),
                new SqlParameter("@PNAME", postdetapprove.PNAME),
                new SqlParameter("@DOORNO", postdetapprove.DOORNO),
                new SqlParameter("@ADDRESS1", postdetapprove.ADDRESS1),
                new SqlParameter("@ADDRESS2", postdetapprove.ADDRESS2),
                new SqlParameter("@AREA", postdetapprove.AREA),
                new SqlParameter("@CITY", postdetapprove.CITY),
                new SqlParameter("@STATE", postdetapprove.STATE),
                new SqlParameter("@COUNTRY", postdetapprove.COUNTRY),
                new SqlParameter("@PINCODE", postdetapprove.PINCODE),
                new SqlParameter("@MOBILE", postdetapprove.MOBILE),
                new SqlParameter("@EMAIL", postdetapprove.EMAIL),
                new SqlParameter("@DOB", postdetapprove.DOB),
                new SqlParameter("@APPVER", postdetapprove.APPVER),
                new SqlParameter("@IDPROOF", postdetapprove.IDPROOF),
                new SqlParameter("@IDPROOFNO", postdetapprove.IDPROOFNO),
                new SqlParameter("@IDPROOFNO2", postdetapprove.IDPROOFNO2),
                new SqlParameter("@INSAMOUNT", postdetapprove.INSAMOUNT),
                new SqlParameter("@INSWEIGHT", postdetapprove.INSWEIGHT),
                new SqlParameter("@SCHEMEID", postdetapprove.SCHEMEID),
                new SqlParameter("@BANKNAME",string.IsNullOrEmpty(postdetapprove.BANKNAME) ? "" : postdetapprove.BANKNAME),
                new SqlParameter("@BRANCHNAME", string.IsNullOrEmpty(postdetapprove.BRANCHNAME) ? "" : postdetapprove.BRANCHNAME),
                new SqlParameter("@IFSCCODE", string.IsNullOrEmpty(postdetapprove.IFSCCODE) ? "" : postdetapprove.IFSCCODE),
                new SqlParameter("@ACCOUNTNUMBER", string.IsNullOrEmpty(postdetapprove.ACCOUNTNUMBER) ?"" : postdetapprove.ACCOUNTNUMBER),
                };
                DataTable rowid = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, Tran);
                var row = rowid.Rows[0];
                ROWID = row["ROWID"].ToString();
                Tran.Commit();
                return ROWID;
            }

            catch (SqlException Ex)
            {
                if (Tran != null)
                {
                    Tran.Rollback();
                }
                return BadRequest($"An error occurred: {Ex.InnerException.Message}").ToString();
            }
        }
        #endregion



        //Checked and Verified--JP --not used currently in app
        #region TestPostSchemePG
        [HttpPost]
        [Route("TestPostSchemePG")]
        public async Task TestPostSchemePG([FromBody] Schemepg Scheme)
        {
            string Tranid = "";
            var Tran = G_Obj.Cn.BeginTransaction();
            try
            {
                for (int i = 2; i <= 330; i++)
                {
                    string strSql = "INSERTSCHEMEPG";
                    SqlParameter[] parameters =
                    {
                new SqlParameter("@GROUPCODE", Scheme.GROUPCODE),
                new SqlParameter("@REGNO", Scheme.REGNO),
                new SqlParameter("@INSTALLMENT", i),
                new SqlParameter("@AMOUNT", Scheme.AMOUNT),
                new SqlParameter("@WEIGHT", Scheme.WEIGHT),
                new SqlParameter("@RATE", Scheme.RATE),
                new SqlParameter("@SYSTEMID", string.IsNullOrEmpty(Scheme.SYSTEMID) ? "" : Scheme.SYSTEMID),
                new SqlParameter("@UMOBILENO", Scheme.UMOBILENO),
                new SqlParameter("@SCHEME", Scheme.SCHEMEID),
                new SqlParameter("@PNAME", Scheme.PNAME),
                new SqlParameter("@DOORNO", Scheme.DOORNO),
                new SqlParameter("@ADDRESS1", Scheme.ADDRESS1),
                new SqlParameter("@ADDRESS2", Scheme.ADDRESS2),
                new SqlParameter("@AREA", Scheme.AREA),
                new SqlParameter("@CITY", Scheme.CITY),
                new SqlParameter("@STATE", Scheme.STATE),
                new SqlParameter("@PINCODE", Scheme.PINCODE),
                new SqlParameter("@MOBILE", Scheme.MOBILE),
                new SqlParameter("@PAYMENTID", i + 789),
                new SqlParameter("@RECEIPTNO", i + 987),
                new SqlParameter("@EMAIL", Scheme.EMAIL),
                new SqlParameter("@COMPANYID", string.IsNullOrEmpty(Scheme.COMPANYID) ? "" : Scheme.COMPANYID),
                new SqlParameter("@APPVERSION", string.IsNullOrEmpty(Scheme.APPVERSION) ? "" : Scheme.APPVERSION),
                };
                    G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, Tran);
                }

                Tran.Commit();
            }
            catch (SqlException Ex)
            {
                if (Tran != null)
                {
                    Tran.Rollback();
                }
                throw new Exception("An error occurred during the transaction.", Ex);
            }
            catch (Exception Ex)
            {
                if (Tran != null)
                {
                    Tran.Rollback();
                }
                throw new Exception("An unexpected error occurred.", Ex);
            }
        }
        #endregion



        //joinscheme/BindGiftVC?groupcode=GD5000&regno=250393
        #region BindGiftVC
        [HttpGet]
        [Route("BindGiftVC")]
        public IHttpActionResult BindGiftVC(string groupcode,string regno)
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT A.GROUPCODE,A.REGNO,A.AMOUNT ACTUALAMOUNT,B.AMOUNT GIFTVOUCHER,A.ENTREFNO GIFTCODE,");
                _stringBuilder.AppendLine($"A.RDATE RDATE,B.DUEDATE EXPIRYDATE FROM SCHEMETRAN A LEFT JOIN OUTSTANDING B ON A.ROWID=B.SNO ");
                _stringBuilder.AppendLine($"WHERE A.GROUPCODE='{groupcode}' AND A.REGNO={regno} AND ISNULL(B.BATCHNO,'')=''");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new bindgiftvc
                {
                    groupcode = row["GROUPCODE"].ToString(),
                    regno = row["REGNO"].ToString(),
                    actualamount = row["ACTUALAMOUNT"].ToString(),
                    giftvoucher = row["GIFTVOUCHER"].ToString(),
                    giftcode = row["GIFTCODE"].ToString(),
                    rdate = Convert.ToDateTime(row["RDATE"]).ToString("dd/MM/yyyy"),
                    expirydate = Convert.ToDateTime(row["EXPIRYDATE"]).ToString("dd/MM/yyyy"),
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
        #endregion

        public class postrecpay
        {
            public string COSTID { get; set; }
            public string GROUPCODE { get; set; }
            public int REGNO { get; set; }
            public decimal AMOUNT { get; set; }
            public decimal WEIGHT { get; set; }
            public int TRANNO { get; set; }
            public string TRANTYPE { get; set; }
            public string NARRATION { get; set; }
            public string SYSTEMID { get; set; }
            public string USERID { get; set; }
            public string ENTREFNO { get; set; }
            public string PAYMODE { get; set; }
            public string CANCEL { get; set; }
            public string APPVER { get; set; }
            public string FLAG { get; set; }
            public int SCHEMEID { get; set; }
        }


        //Checked and Verified
        #region PostRecPay
        [HttpPost]
        [Route("PostRecPay")]
        public async Task<string> PostRecPay([FromBody] postrecpay postrecpay)
        {
            string SNO = "";
            var Tran = G_Obj.Cn.BeginTransaction();
            try
            {
                string strSql = "INSERT_RECPAY ";
                SqlParameter[] parameters =
                {
                new SqlParameter("@SNO", SqlDbType.Int) { Direction = ParameterDirection.Output },
                new SqlParameter("@COSTID", postrecpay.COSTID),
                new SqlParameter("@GROUPCODE", postrecpay.GROUPCODE),
                new SqlParameter("@REGNO", postrecpay.REGNO),
                new SqlParameter("@AMOUNT", postrecpay.AMOUNT),
                new SqlParameter("@WEIGHT", postrecpay.WEIGHT),
                new SqlParameter("@TRANNO", postrecpay.TRANNO),
                new SqlParameter("@TRANTYPE", postrecpay.TRANTYPE),
                new SqlParameter("@NARRATION", string.IsNullOrEmpty(postrecpay.NARRATION) ? "" : postrecpay.NARRATION),
                new SqlParameter("@SYSTEMID", postrecpay.SYSTEMID),
                new SqlParameter("@USERID", postrecpay.USERID),
                new SqlParameter("@ENTREFNO", postrecpay.ENTREFNO),
                new SqlParameter("@PAYMODE", postrecpay.PAYMODE),
                new SqlParameter("@CANCEL", string.IsNullOrEmpty(postrecpay.CANCEL) ? "" : postrecpay.CANCEL),
                new SqlParameter("@APPVER", postrecpay.APPVER),
                new SqlParameter("@FLAG", string.IsNullOrEmpty(postrecpay.FLAG) ? "" : postrecpay.FLAG),
                new SqlParameter("@SCHEMEID", postrecpay.SCHEMEID),
                };

                DataTable sno = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, Tran);
                SNO = parameters[0].Value.ToString();

                Tran.Commit();
                return "Your Digi Gold sell request has been received successfully. \nThe amount will be processed within 5–7 working days and credited to your registered bank account.";
                }
                catch (SqlException Ex)
                {
                    if (Tran != null)
                    {
                        Tran.Rollback();
                    }
                    return BadRequest($"An error occurred: {Ex.InnerException.Message}").ToString();
                }
        }
        #endregion
    }
}
