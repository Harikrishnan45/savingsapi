
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;
namespace CommonSavings.Controllers
{
    [RoutePrefix("Paydue")]
    public class PaydueController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        public GlobalMethods G_Obj = new GlobalMethods();
        public readonly HttpClient _httpClient;

        //Not used Currently
        #region PostMonthEntry
        [HttpPost]
        [Route("PostMonthEntry")]
        public IHttpActionResult PostMonthEntry([FromBody] MonthEntry entry)
        {
            if (entry == null)
            {
                return BadRequest("Invalid month entry data.");
            }
            try
            {
                using (var tran = G_Obj.Cn.BeginTransaction())
                {
                    string strSql = "INSERTSCHEMETRAN";
                    SqlParameter[] parameters =
                    {
                new SqlParameter("@COSTID", G_Obj.CnCostId),
                new SqlParameter("@GROUPCODE", entry.GROUPCODE),
                new SqlParameter("@REGNO", entry.REGNO),
                new SqlParameter("@AMOUNT", entry.AMOUNT),    
                new SqlParameter("@WEIGHT", entry.WEIGHT),
                new SqlParameter("@SWEIGHT", "0"),
                new SqlParameter("@GRSWT", entry.WEIGHT),
                new SqlParameter("@RATE", entry.RATE),
                new SqlParameter("@SRATE", "0"),
                new SqlParameter("@ACCODE", "ONLINE"),
                new SqlParameter("@MODEPAY", "R"),
                new SqlParameter("@INSTALLMENT", entry.INS),
                new SqlParameter("@REMARKS", string.Empty),
                    };

                    var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, tran);
                    tran.Commit();
                    return Ok(PostMonthEntryToJson(dataTable));

                }
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

          

        public ReturnPostMonthEntry PostMonthEntryToJson(DataTable dataTable)
        {
            if (dataTable.Rows.Count > 0)
            {
                return new ReturnPostMonthEntry
                {
                    RECEIPTNO = dataTable.Rows[0]["RECEIPTNO"].ToString(),
                    ENTREFNO = dataTable.Rows[0]["ENTREFNO"].ToString(),
                };
            }
            return new ReturnPostMonthEntry(); 
        }
        #endregion


        //Checked and Verified--JP
        //Paydue/GetLiveSchemes?Mobileno=9080234547
        #region GetLiveSchemes
        [HttpGet]
        [Route("GetLiveSchemes")]
        public IHttpActionResult GetLiveSchemes(string MobileNo,string metaltype = "")
        {
            if (string.IsNullOrEmpty(MobileNo))
            {
                return BadRequest("MobileNo is required.");
            }
            try
            {
                    string strSql = "PAYDUE_GETLIVESCHEMES";
                    var parameters = new SqlParameter[]
                    {
                     new SqlParameter("@MOBILENO", MobileNo),
                     //new SqlParameter("@METALTYPE", metaltype)
                    };
                    var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters,null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Schemes not Found.");
                }

                var liveSchemesList = dataTable.AsEnumerable().Select(row => new LiveSchemes_PD
                {
                    COSTID = row["COSTID"].ToString(),
                    SCHEMEID = row["SCHEMEID"].ToString(),
                    SCHEMENAME = row["SCHEMENAME"].ToString(),
                    GROUPCODE = row["GROUPCODE"].ToString(),
                    REGNO = row["REGNO"].ToString(),
                    PNAME = row["PNAME"].ToString(),
                    MOBILENO = row["MOBILENO"].ToString(),
                    ISMULTIPLE = row["ISMULTIPLE"].ToString(),
                    MULTIPLEAMT = row["MULTIPLEAMT"].ToString(),
                    INSAMOUNT = row["INSAMOUNT"].ToString(),
                    INSWEIGHT = row["INSWEIGHT"].ToString(),
                    PAINDINS = row["PAINDINS"].ToString(),
                    NOOFINS = row["NOOFINS"].ToString(),
                    AMOUNT = row["AMOUNT"].ToString(),
                    WEIGHT = row["WEIGHT"].ToString(),
                    WEIGHTLEDGER = row["WEIGHTLEDGER"].ToString(),
                    ACTIVE = row["ACTIVE"].ToString(),
                    MAXINSPERMONTH = row.Field<int>("MAXINSPERMONTH"),
                    PAIDINSPERDAY = row.Field<int>("PAIDINSPERDAY"),
                    PAIDINSMONTH = row.Field<int>("PAIDINSMONTH"),
                    SCHEMETYPE = row["SCHEMETYPE"].ToString(),
                    FIXEDINS = row["FIXEDINS"].ToString(),
                    VARINS = row["VARINS"].ToString(),
                    INSBY = row["INSBY"].ToString(),
                    //DUEDATE = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy"),
                    JOINDATE = Convert.ToDateTime(row["JOINDATE"]).ToString("dd/MM/yyyy"),
                    DUEDATE = (row["INSBY"].ToString().ToUpper() == "D" ? Convert.ToDateTime(row["JOINDATE"]).AddDays(row.Field<int>("DUEDAYS")) : Convert.ToDateTime(row["JOINDATE"]).AddMonths(row.Field<int>("DUEDAYS"))).ToString("dd/MM/yyyy"),
                    METALTYPE = row["METALTYPE"].ToString(),
                    REMARKS = row["REMARKS"].ToString(),
                    LOCKACTIVE = row["LOCKACTIVE"].ToString(),
                    //REDEEMTYPE = row["REDEEMTYPE"].ToString(),
                    //IMAGES = row["IMAGE"].ToString()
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
        //Paydue/GetLiveSchemesWeb?Mobileno=8838796158
        #region GetLiveSchemesWeb
        [HttpGet]
        [Route("GetLiveSchemesWeb")]
        public IHttpActionResult GetLiveSchemesWeb(string groupcode, string regno)
        {
            if (string.IsNullOrEmpty(groupcode))
            {
                return BadRequest("Groupcode is required.");
            }
            if (string.IsNullOrEmpty(regno))
            {
                return BadRequest("Regno is required.");
            }
            try
            {
                string strSql = "PAYDUE_GETLIVESCHEMES_WEB";
                var parameters = new SqlParameter[]
                {
                     new SqlParameter("@GROUPCODE", groupcode),
                     new SqlParameter("@REGNO", regno),
                    //new SqlParameter("@METALTYPE", metaltype)
                };
                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Schemes not Found.");
                }

                var liveSchemesList = dataTable.AsEnumerable().Select(row => new LiveSchemes_PD
                {
                    COSTID = row["COSTID"].ToString(),
                    SCHEMEID = row["SCHEMEID"].ToString(),
                    SCHEMENAME = row["SCHEMENAME"].ToString(),
                    GROUPCODE = row["GROUPCODE"].ToString(),
                    REGNO = row["REGNO"].ToString(),
                    PNAME = row["PNAME"].ToString(),
                    MOBILENO = row["MOBILENO"].ToString(),
                    ISMULTIPLE = row["ISMULTIPLE"].ToString(),
                    MULTIPLEAMT = row["MULTIPLEAMT"].ToString(),
                    INSAMOUNT = row["INSAMOUNT"].ToString(),
                    INSWEIGHT = row["INSWEIGHT"].ToString(),
                    PAINDINS = row["PAINDINS"].ToString(),
                    NOOFINS = row["NOOFINS"].ToString(),
                    AMOUNT = row["AMOUNT"].ToString(),
                    WEIGHT = row["WEIGHT"].ToString(),
                    WEIGHTLEDGER = row["WEIGHTLEDGER"].ToString(),
                    ACTIVE = row["ACTIVE"].ToString(),
                    MAXINSPERMONTH = row.Field<int>("MAXINSPERMONTH"),
                    PAIDINSPERDAY = row.Field<int>("PAIDINSPERDAY"),
                    PAIDINSMONTH = row.Field<int>("PAIDINSMONTH"),
                    SCHEMETYPE = row["SCHEMETYPE"].ToString(),
                    FIXEDINS = row["FIXEDINS"].ToString(),
                    VARINS = row["VARINS"].ToString(),
                    DUEDATE = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(1).AddDays(-1).ToString("dd/MM/yyyy"),
                    JOINDATE = Convert.ToDateTime(row["JOINDATE"]).ToString("dd/MM/yyyy"),
                    METALTYPE = row["METALTYPE"].ToString(),
                    REMARKS = row["REMARKS"].ToString(),
                    LOCKACTIVE = row["LOCKACTIVE"].ToString()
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

        //Checked and Verified--JP--But not used Currently
        #region GetNEwJoinHoldDet
        [HttpGet]
        [Route("GetApprovalDet")]
        public IHttpActionResult GetApprovalDet(string mobileno)
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT A.PERSONALID,A.PNAME,A.MOBILE,B.SCHEMEID,B.SCHEMENAME,A.INSAMOUNT,A.INSWEIGHT,B.WEIGHTLEDGER,");
                _stringBuilder.AppendLine($"B.FIXEDINS,B.VARIABLEINS,A.APPROVED,A.REMARKS FROM PERSONALINFO A INNER JOIN SCHEME B ON A.SCHEMEID=B.SCHEMEID");
                _stringBuilder.AppendLine($"LEFT JOIN SCHEMEMAST C ON A.PERSONALID=C.ROWID WHERE A.APPROVED IN('N','Y','P') AND ISNULL(C.JOINDATE,'')='' AND A.MOBILE='{mobileno}' ORDER BY APPROVED DESC");

                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new Getapprove
                {
                    PNAME = row["PNAME"].ToString(),
                    PERSONALID = row["PERSONALID"].ToString(),
                    MOBILENO = row["MOBILE"].ToString(),
                    SCHEMEID = row["SCHEMEID"].ToString(),
                    SCHEMENAME = row["SCHEMENAME"].ToString(),
                    INSAMOUNT = row["INSAMOUNT"].ToString(),
                    INSWEIGHT = row["INSWEIGHT"].ToString(),
                    WEIGHTLEDGER = row["WEIGHTLEDGER"].ToString(),
                    FIXEDINS = row["FIXEDINS"].ToString(),
                    VARIABLEINS = row["VARIABLEINS"].ToString(),
                    APPROVED = row["APPROVED"].ToString(),
                    REMARKS = row["REMARKS"].ToString(),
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
        //Paydue/GetBonusamt?Groupcode=INDGI&regno=1&Bonustype=Amount
        #region GetBonusamt
        [HttpGet]
        [Route("GetBonusamt")]
        public IHttpActionResult GetBonusamt(string groupcode, string regno,string bonustype)
        {
            try
            {
                if (string.IsNullOrEmpty(groupcode) || string.IsNullOrEmpty(regno) || string.IsNullOrEmpty(bonustype))
                {
                    return BadRequest("groupcode or regno or bonustype should not be empty.");
                }
                bonustype = bonustype.ToUpper();
                string strSql = "";
                if (bonustype == "AMOUNT")
                {
                     strSql = "GET_BONUS_DET";
                }
                else if(bonustype == "WEIGHT")
                {
                     strSql = "GET_BONUSWT_DET";
                }
                else
                {
                    return BadRequest("Invalid bonustype.");
                }
                var parameters = new SqlParameter[]
                    {
                     new SqlParameter("@GROUPCODE", groupcode),
                     new SqlParameter("@REGNO", regno)
                    };
                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }
                var getbonus = dataTable.AsEnumerable().Select(row => new getbonus
                {
                    resultvalue = Convert.ToDouble(row["RESULT"]),
                }).ToList();

                return Ok(getbonus);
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
        //francsis alukas
        //Paydue/GetBonusamtForschemes?Groupcode=INDGI&regno=1&schemeid=Amount

        #region GetBonusamtSchemes
        [HttpGet]
        [Route("GetBonusamtForschemes")]
        public IHttpActionResult GetBonusSchemes(string groupcode, string regno, string schemeid)
        {
            try
            {
                if (string.IsNullOrEmpty(groupcode) || string.IsNullOrEmpty(regno) || string.IsNullOrEmpty(schemeid))
                {
                    return BadRequest("groupcode or regno or schemeid should not be empty.");
                }
                string strSql = "";
               
                strSql = "[GET_BONUS_SCHEMES]";
                var parameters = new SqlParameter[]
                    {
                     new SqlParameter("@GROUPCODE", groupcode),
                     new SqlParameter("@REGNO", regno),
                     new SqlParameter("@SCHEMEID", schemeid)

                    };
                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }
                var getbonus = dataTable.AsEnumerable().Select(row => new getbonusSchemeAmt
                {
                    amount = Convert.ToDouble(row["AMOUNT"]),
                    bonusamount = Convert.ToDouble(row["BONUSAMT"]),
                }).ToList();

                return Ok(getbonus);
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
        //Paydue/Get_DigiData?Groupcode=ININKJCC/5&regno=1
        #region Get_DigiData
        [HttpGet]
        [Route("Get_DigiData")]
        public IHttpActionResult Get_DigiData(string groupcode, int regno, int schemeid = 0)
        {
            if (string.IsNullOrEmpty(groupcode) || regno == 0)
            {
                return BadRequest("groupcode and regno is required.");
            }

            try
            {
                //int checkschemeid = (int)Convert.ToInt64(G_Obj.GetSqlValue(
                //    $"SELECT SCHEMEID FROM SCHEMEMAST WHERE GROUPCODE='{groupcode}' AND REGNO={regno}",
                //    G_Obj.Cn, null));

                //if (checkschemeid != schemeid)
                //{
                //    return BadRequest("groupcode and regno doesn't match with schemeid.");
                //}

                string strSql = "GET_DIGI_DATA";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@GROUPCODE", groupcode),  
                    new SqlParameter("@REGNO", regno),
                    //new SqlParameter("@SCHEMEID_OPT", schemeid)
                };

                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }

                var result = new List<Dictionary<string, object>>();

                foreach (DataRow row in dataTable.Rows)
                {
                    var dict = new Dictionary<string, object>();
                    foreach (DataColumn col in dataTable.Columns)
                    {
                        dict[col.ColumnName] = row[col];
                    }
                    result.Add(dict);
                }

                return Ok(result);
            }
            catch (SqlException sqlEx)
            {
                return BadRequest(sqlEx.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        #endregion


        #region TestPostMonthEntry

        [HttpPost]
        [Route("TestPostMonthEntry")]
        public void TestPostMonthEntry([FromBody] MonthEntry entry)
        {
            using (var tran = G_Obj.Cn.BeginTransaction())
            {
                try
                {
                    DateTime currentDate = DateTime.Now;

                    for (int i = 2; i <= 330; i++)
                    {
                        DateTime installmentDate = currentDate.AddDays(i - 1);
                        string formattedDate = installmentDate.ToString("yyyy-MM-dd HH:mm:ss");

                        string strSql = "INSERTSCHEMETRAN";
                        SqlParameter[] parameters =
                        {
                    new SqlParameter("@COSTID", G_Obj.CnCostId),
                    new SqlParameter("@GROUPCODE", entry.GROUPCODE),
                    new SqlParameter("@REGNO", entry.REGNO),
                    new SqlParameter("@AMOUNT", entry.AMOUNT),
                    new SqlParameter("@WEIGHT", entry.WEIGHT),
                    new SqlParameter("@SWEIGHT", "0"),
                    new SqlParameter("@GRSWT", entry.WEIGHT),
                    new SqlParameter("@RATE", entry.RATE),
                    new SqlParameter("@SRATE", "0"),
                    new SqlParameter("@ACCODE", "ONLINE"),
                    new SqlParameter("@MODEPAY", "R"),
                    new SqlParameter("@INSTALLMENT", i),
                    new SqlParameter("@REMARKS", string.Empty),
                    new SqlParameter("@PAYMENTID", i + 789),
                    new SqlParameter("@UPDATED", formattedDate)
                };

                        G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, tran);
                    }

                    tran.Commit();
                }
                catch (Exception Ex)
                {
                    if (G_Obj.Tran != null)
                    {
                        G_Obj.Tran.Rollback();
                    }
                    throw new Exception("An unexpected error occurred.", Ex);
                }
            }
        }


        #endregion


        //Checked and Verified--JP
        //Paydue/GetPendingStatus?GROUPCODE=PATLFSG&REGNO=2709
        #region GetPendingStatus
        [HttpGet]
        [Route("GetPendingStatus")]
        public IHttpActionResult GetPendingStatus(string groupcode, string regno)
        {
            try
            {
                StringBuilder _stringBuilder = new StringBuilder();

                _stringBuilder.AppendLine(@"
                SELECT TOP 1  
                DATEADD(SECOND, DATEDIFF(SECOND, 0, ACTUALTIME), TRANDATE) AS DATETIMEVALUE, 
                RESULT FROM SCHEMEPG  WHERE GROUPCODE = @groupcode  AND REGNO = @regno  ORDER BY ROWID DESC");

                using (var cmd = new SqlCommand(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran))
                {
                    cmd.Parameters.AddWithValue("@groupcode", groupcode);
                    cmd.Parameters.AddWithValue("@regno", regno);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var result = new Dictionary<string, string>
                            {
                                 { "DateTimeValue", reader["DATETIMEVALUE"].ToString() },
                                 { "Result", reader["RESULT"].ToString() }
                            };
                            return Ok(result);
                        }
                    }
                }
                // If no data found
                return Ok(new Dictionary<string, string>
                {
                    { "Message", "No data found" }
                });
            }
            catch (Exception Ex)
            {
                return BadRequest($"Error in getting status: {Ex.Message}");
            }
        }
        #endregion

        public class getrecpay
        {
            public string GROUPCODE { get; set; }
            public int REGNO { get; set; }
        }

        // Response model
        public class recpayresponse
        {
            public int SNO { get; set; }
            public string COSTID { get; set; }
            public string GROUPCODE { get; set; }
            public int REGNO { get; set; }
            public decimal AMOUNT { get; set; }
            public decimal WEIGHT { get; set; }
            public int TRANNO { get; set; }
            public string TRANDATE { get; set; }
            public string UPDATED { get; set; }
            public string UPTIME { get; set; }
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
        #region GetRecPay
        [HttpPost]
        [Route("GetRecPay")]
        public IHttpActionResult GetRecPay([FromBody] getrecpay getrecpay)
        {
            try
            {
                string strSql = "GET_RECPAY ";
                SqlParameter[] parameters =
                {
                new SqlParameter("@GROUPCODE", getrecpay.GROUPCODE),
                new SqlParameter("@REGNO", getrecpay.REGNO),
                };

                DataTable result = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);

                if (result.Rows.Count > 0)
                {
                    var recpayList = new List<recpayresponse>();

                    foreach (DataRow row in result.Rows)
                    {
                        recpayList.Add(new recpayresponse
                        {
                            SNO = Convert.ToInt32(row["SNO"]),
                            COSTID = row["COSTID"].ToString(),
                            GROUPCODE = row["GROUPCODE"].ToString(),
                            REGNO = Convert.ToInt32(row["REGNO"]),
                            AMOUNT = Convert.ToDecimal(row["AMOUNT"]),
                            WEIGHT = Convert.ToDecimal(row["WEIGHT"]),
                            TRANNO = Convert.ToInt32(row["TRANNO"]),
                            TRANDATE = row["TRANDATE"].ToString(),
                            UPDATED = row["UPDATED"].ToString(),
                            UPTIME = row["UPTIME"].ToString(),
                            TRANTYPE = row["TRANTYPE"].ToString(),
                            NARRATION = row["NARRATION"].ToString(),
                            SYSTEMID = row["SYSTEMID"].ToString(),
                            USERID = row["USERID"].ToString(),
                            ENTREFNO = row["ENTREFNO"].ToString(),
                            PAYMODE = row["PAYMODE"].ToString(),
                            CANCEL = row["CANCEL"].ToString(),
                            APPVER = row["APPVER"].ToString(),
                            FLAG = row["FLAG"].ToString(),
                            SCHEMEID = Convert.ToInt32(row["SCHEMEID"])
                        });
                    }

                    return Ok(recpayList);
                }

                return NotFound();
            }
            catch (SqlException Ex)
            {
                return BadRequest($"An error occurred: {Ex.Message}");
            }
        }
        #endregion

        //LEDGEND SARAVANA STORES
        #region Payment_process
        [HttpGet]
        [Route("PAYMENT_PROCESS")]
        public string payment_process_method(string groupcode, string regno, string entrydate)
        {
            if (string.IsNullOrEmpty(groupcode))
            {
                return "Groupcode is Empty";
            }
            if (string.IsNullOrEmpty(regno))
            {
                return "Regno is Empty";
            }
            if (string.IsNullOrEmpty(entrydate))
            {
                entrydate = "";
            }

            double weight = 0;
            string payflag = "";
            string Tranid = "";
            string FLAG = "N";

            var query = "IRREGULAR_CUSTOMER_GROUPCODE_REGNO";
            SqlParameter[] parameters =
               {
                new SqlParameter("@GROUPCODE", groupcode),
                new SqlParameter("@REGNO", regno),
                new SqlParameter("@ENTRYDATE", entrydate),
                };

            var result = G_Obj.GetSP_ExecSqlQry(query, G_Obj.Cn, parameters,null);
            List<dynamic> dtlockpay = new List<dynamic>();
            

            foreach (DataRow row in result.Rows)
            {
                dynamic obj = new ExpandoObject();
                var dict = (IDictionary<string, object>)obj;

                foreach (DataColumn col in result.Columns)
                {
                    dict[col.ColumnName] = row[col];
                }

                dtlockpay.Add(obj);
            }

            int mthdiff = 0;
            if (dtlockpay.Count > 0)
            {
                if (dtlockpay.Any(s => s.DIFFER < 0))
                {
                    mthdiff = dtlockpay.Where(s => s.DIFFER < 0).Sum(s => s.DIFFER);
                }
            }

            // Set flag based on mthdiff
            if (mthdiff < -1)
            {
                FLAG = "N";
                return FLAG;
            }
            else if (mthdiff == -1)
            {
                string lockpay = G_Obj.GetSoftControl("LOCK_PAYDIFF");
                string LOCKALERT = G_Obj.GetSoftControl("PAYLOCKALERT");
                string differnextcheck = "N";
                string Costidnextcheck = "";

                for (int i = 0; i < dtlockpay.Count; i++)
                {
                    int differ = Convert.ToInt32(string.IsNullOrEmpty(dtlockpay[i].DIFFER.ToString()) ? "0" : dtlockpay[i].DIFFER.ToString());

                    if (differ < -1)
                    {
                        return "N";
                    }
                    else if (differ == -1)
                    {
                        differnextcheck = "Y";
                        FLAG = "N";
                    }
                    else
                    {
                        Costidnextcheck = dtlockpay[i].COSTID.ToString();
                        if (differnextcheck == "Y" && Costidnextcheck == "IN")
                        {
                            FLAG = "N";
                        }
                        else if (differnextcheck == "Y" && Costidnextcheck != "IN")
                        {
                            FLAG = "Y";
                            return FLAG;
                        }
                        else
                        {
                            FLAG = "Y";
                        }
                    }
                }
            }
            else if (mthdiff == 0)
            {
                FLAG = "Y";
                return FLAG;
            }

            return FLAG;
        }
        #endregion

        [HttpGet]
        [Route("GETPENDINGTRANSACTIONS_T")]
        public List<pendingtransactiondet> GETPENDINGTRANSACTIONS_T(string Groupcode, string Regno)
        {

            string StrSql = "";
            var results = new List<pendingtransactiondet>();
            DateTime now = DateTime.Now;
            DateTime sevenDaysAgo = now.AddDays(-7);
            string formattedDate = sevenDaysAgo.ToString("yyyy-MM-dd");

            string str_sql = null;
            str_sql = "  SELECT * FROM SCHEMEPG WHERE RESULT='' OR ISNULL(RECEIPTNO,'')='' AND RESULT='SUCCESS' AND GROUPCODE = '" + Groupcode + "' AND REGNO = '" + Regno + "' AND TRANDATE >= '" + formattedDate + "'";
            DataTable dt_tran_ = G_Obj.GetSqlData(str_sql, G_Obj.Cn, null);
            if (dt_tran_.Rows.Count > 0)
            {
                str_sql = null;
                str_sql = "UPDATE SCHEMEPG SET RESULT='PENDING',VERIFIED=''  WHERE RESULT='' AND GROUPCODE = '" + Groupcode + "' AND REGNO = '" + Regno + "' AND TRANDATE >= '" + formattedDate + "'";
                G_Obj.ExecSqlQry(StrSql, G_Obj.Cn, G_Obj.Tran);

                str_sql = null;
                str_sql = "UPDATE SCHEMEPG SET RESULT='PENDING',VERIFIED='',PAYMENTID=''  WHERE ISNULL(RECEIPTNO,'')='' AND RESULT='SUCCESS' AND GROUPCODE = '" + Groupcode + "' AND REGNO = '" + Regno + "' AND TRANDATE >= '" + formattedDate + "'";
                G_Obj.ExecSqlQry(StrSql, G_Obj.Cn, G_Obj.Tran);
            }

            short datacount = 0;
            DataTable dt = G_Obj.GetSP_ExecSqlQry(
                "GET_PENDINGTRANSACTIONS_T",
                G_Obj.Cn,
                new SqlParameter[]
                {
            new SqlParameter("@GROUPCODE", Groupcode),
            new SqlParameter("@REGNO", Regno),
            new SqlParameter("@DATE", formattedDate)
                },
                G_Obj.Tran
            );

            // ✅ Use the same results variable, do NOT declare again
            foreach (DataRow row in dt.Rows)
            {
                // Handle TRANDATE safely
                string trandateStr = "";
                if (row["TRANDATE"] != DBNull.Value)
                {
                    DateTime tempDate;
                    // Try parse, if it fails just use string as is
                    if (DateTime.TryParse(row["TRANDATE"].ToString(), out tempDate))
                        trandateStr = tempDate.ToString("dd-MM-yyyy");
                    else
                        trandateStr = row["TRANDATE"].ToString();
                }

                // Handle ACTUALTIME safely
                string trantimeStr = "";
                if (row["ACTUALTIME"] != DBNull.Value)
                {
                    DateTime tempTime;
                    if (DateTime.TryParse(row["ACTUALTIME"].ToString(), out tempTime))
                        trantimeStr = tempTime.ToString("HH:mm:ss");
                    else
                        trantimeStr = row["ACTUALTIME"].ToString();
                }

                // Add to results
                var item = new pendingtransactiondet
                {
                    Count = row["COUNT"]?.ToString() ?? "0",
                    trandate = trandateStr,
                    trantime = trantimeStr
                };

                results.Add(item);

                // Update datacount safely
                short tempCount;
                if (short.TryParse(item.Count, out tempCount))
                    datacount = tempCount;
                else
                    datacount = 0;
            }

            if (datacount > 0)
            {

                datacount = 1;
                try
                {

                    string strsql = " SELECT  A.SYSTEMID,(CASE WHEN ISNULL(B.PNAME, '') = '' THEN(CASE WHEN ISNULL(A.GROUPCODE, '') = ''";
                    strsql += "THEN 'EMPTY' ELSE(SELECT PNAME FROM SCHEMEMAST WHERE GROUPCODE = A.GROUPCODE AND REGNO = A.REGNO) END)ELSE B.PNAME END)PNAME,";
                    strsql += "(CASE WHEN ISNULL(B.DOORNO,'')= '' THEN 'EMPTY' ELSE B.DOORNO END )DOORNO,";
                    strsql += "(CASE WHEN ISNULL(B.ADDRESS1,'')= '' THEN 'EMPTY'ELSE B.ADDRESS1 END )ADDRESS1,";
                    strsql += "(CASE WHEN ISNULL(B.ADDRESS2,'')= '' THEN 'EMPTY' ELSE B.ADDRESS2 END )ADDRESS2,";
                    strsql += "(CASE WHEN ISNULL(B.AREA,'')= '' THEN 'EMPTY'ELSE B.AREA END )AREA,";
                    strsql += "(CASE WHEN ISNULL(B.CITY,'')= '' THEN 'CHENNAI'ELSE B.CITY END )CITY,";
                    strsql += "(CASE WHEN ISNULL(B.STATE,'')= '' THEN 'TAMILNADU' ELSE B.STATE END )STATE,";
                    strsql += "(CASE WHEN ISNULL(B.COUNTRY,'')= '' THEN 'INDIA'ELSE B.COUNTRY END )COUNTRY,";
                    strsql += "(CASE WHEN ISNULL(B.PINCODE,'')= '' THEN 'EMPTY' ELSE B.PINCODE END )PINCODE,";
                    strsql += "A.UMOBILENO MOBILE, B.EMAIL,A.SCHEMEID,A.COMPANYID,";
                    strsql += "CONVERT(VARCHAR, TRANDATE, 105)DATE,A.TRANID,A.PAYMENTID,A.SYSTEMID";
                    strsql += ",A.WEIGHT,A.RATE,A.INSTALLMENT,A.AMOUNT,A.UMOBILENO,A.GROUPCODE,A.REGNO FROM SCHEMEPG AS A";
                    strsql += " LEFT JOIN PERSONALINFO AS B ON A.TRANID = B.PERSONALID";
                    strsql += " WHERE ";
                    strsql += " ISNULL(VERIFIED,'')<>'Y' AND ISNULL(RECEIPTNO,'')='' AND ISNULL(ENTREFNO,'')='' AND   RESULT IN ('PENDING','AWAITED') AND SYSTEMID IN ('APP','IOS') AND GROUPCODE = '" + Groupcode + "' AND REGNO = '" + Regno + "' AND TRANDATE >='" + formattedDate + "'";
                    DataTable dttran = new DataTable();
                    dttran = G_Obj.GetSqlData(strsql, G_Obj.Cn, G_Obj.Tran);
                    if (dttran.Rows.Count > 0)
                    {
                        PaydueController _PaymentVerificationController = new PaydueController();
                        //_PaymentVerificationController.TechnoprocessStatusApi(dttran, "APP")/*;*/

                    }

                }
                catch (Exception ex)
                {
                    datacount = 1;
                }
            }
            else
            {
                datacount = 0;
            }
            return results;
        }

        public class pendingtransactiondet
        {
            public string Count { get; set; }
            public string trandate { get; set; }
            public string trantime { get; set; }
        }
    }
}