using System;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;

namespace CommonSavings.Controllers
{
    [RoutePrefix("Ledger")]
    public class LedgerController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        public GlobalMethods G_Obj = new GlobalMethods();
        public readonly HttpClient _httpClient;


        //Checked and Verified--JP
        //Ledger/GetLiveSchemes?MobileNo=8838796158
        #region GetLivescheme
        [HttpGet]
        [Route("GetLiveSchemes")]
        public IHttpActionResult GetLiveSchemes(string MobileNo,string metaltype="")
        {
            try
            {

                string strSql = "GET_LEDGER_SUM";
                var parameters = new SqlParameter[]
                    {
                     new SqlParameter("@MOBILENO", MobileNo),
                     //new SqlParameter("@METALTYPE", metaltype)
                    };
                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }
                var liveSchemesList = dataTable.AsEnumerable().Select(row => new LiveSchemes
                {
                    COSTID = Convert.ToString(row["COSTID"]),
                    SCHEMEID = Convert.ToString(row["SCHEMEID"]),
                    SCHEMENAME = Convert.ToString(row["SCHEMENAME"]),
                    GROUPCODE = Convert.ToString(row["GROUPCODE"]),
                    REGNO = Convert.ToString(row["REGNO"]),
                    PNAME = Convert.ToString(row["PNAME"]),
                    MOBILENO = Convert.ToString(row["MOBILENO"]),
                    INSAMOUNT = Convert.ToString(row["INSAMOUNT"]),
                    PAINDINS = Convert.ToString(row["PAINDINS"]),
                    NOOFINS = Convert.ToString(row["NOOFINS"]),
                    AMOUNT = Convert.ToString(row["AMOUNT"]),
                    WEIGHT = Convert.ToString(row["WEIGHT"]),
                    WEIGHTLEDGER = Convert.ToString(row["WEIGHTLEDGER"]),
                    MAXINSPERMONTH = Convert.ToInt16(row["MAXINSPERMONTH"]),
                    PAIDINSMONTH = Convert.ToInt16(row["PAIDINSMONTH"]),
                    METALTYPE = Convert.ToString(row["METALTYPE"]),
                    INSBY = Convert.ToString(row["INSBY"]),
                    REDEEMTYPE = Convert.ToString(row["REDEEMTYPE"]),
                    JOINDATE = Convert.ToDateTime(row["JOINDATE"]).ToString("dd/MM/yyyy"),
                    DUEDATE = (row["INSBY"].ToString().ToUpper() == "D" ? Convert.ToDateTime(row["JOINDATE"]).AddDays(row.Field<int>("DUEDAYS")) : Convert.ToDateTime(row["JOINDATE"]).AddMonths(row.Field<int>("DUEDAYS"))).ToString("dd/MM/yyyy"),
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
        #region LoadLiveschemeDet
        [HttpPost]
        [Route("GetLedgerDet")]
        public IHttpActionResult GetLedgerDet(ledgerparams ledgerparams)
        {
            try
            {
                if (ledgerparams == null || string.IsNullOrEmpty(ledgerparams.groupcode) || string.IsNullOrEmpty(ledgerparams.regno))
                {
                    return BadRequest("Missing required input parameters.");
                }

                string strSql = "SP_REORDER_INS";
                SqlParameter[] parameters =
                {
            new SqlParameter("@GROUPCODE", ledgerparams.groupcode),
            new SqlParameter("@REGNO", ledgerparams.regno),
        };

                G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, G_Obj.Tran);

                strSql = "SP_REORDER_SAMEINSNOPERMONTH";
                SqlParameter[] parameters1 =
                {
            new SqlParameter("@GROUPCODE",  ledgerparams.groupcode),
            new SqlParameter("@REGNO", ledgerparams.regno),
            new SqlParameter("@SYSID", ledgerparams.mobileno ?? string.Empty),
            new SqlParameter("@SAVINGDB", G_Obj.savingsdb),
            new SqlParameter("@SAVINGTRANDB", G_Obj.savingsdb),
        };

                G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters1, G_Obj.Tran);

                strSql = "GET_LEDGER_DET";
                SqlParameter[] parameters2 =
                {
            new SqlParameter("@GROUPCODE", ledgerparams.groupcode),
            new SqlParameter("@REGNO", ledgerparams.regno),
        };

                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters2, G_Obj.Tran);

                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Ok(Enumerable.Empty<LedgerDet>());
                }

                var liveSchemesList = dataTable.AsEnumerable().Select(row => new LedgerDet
                {
                    INSTALLMENT = row.Table.Columns.Contains("INSTALLMENT") ? row["INSTALLMENT"]?.ToString() : null,
                    RECEIPTNO = row.Table.Columns.Contains("RECEIPTNO") ? row["RECEIPTNO"]?.ToString() : null,
                    RDATE = row.Table.Columns.Contains("RDATE") ? row["RDATE"]?.ToString() : null,
                    RATE = row.Table.Columns.Contains("RATE") ? row["RATE"]?.ToString() : null,
                    AMOUNT = row.Table.Columns.Contains("AMOUNT") ? row["AMOUNT"]?.ToString() : null,
                    WEIGHT = row.Table.Columns.Contains("WEIGHT") ? row["WEIGHT"]?.ToString() : null,
                    TOTAMOUNT = row.Table.Columns.Contains("TOTAMOUNT") ? row["TOTAMOUNT"]?.ToString() : null,
                    TOTWEIGHT = row.Table.Columns.Contains("TOTWEIGHT") ? row["TOTWEIGHT"]?.ToString() : null,
                    MODEPAY = row.Table.Columns.Contains("MODEPAY") ? row["MODEPAY"]?.ToString() : null,
                    BONUS = row.Table.Columns.Contains("BONUS") ? row["BONUS"]?.ToString() : null,
                    WEIGHT_WITH_WASTAGE = row.Table.Columns.Contains("WEIGHT_WITH_WASTAGE") ? row["WEIGHT_WITH_WASTAGE"]?.ToString() : null,
                    WEIGHT_WITHOUT_WASTAGE = row.Table.Columns.Contains("WEIGHT_WITHOUT_WASTAGE") ? row["WEIGHT_WITHOUT_WASTAGE"]?.ToString() : null,
                    ELITESCHEMEWEIGHT = row.Table.Columns.Contains("ELITEWEIGHT") ? row["ELITEWEIGHT"]?.ToString() : null,
                    ELITESCHEMEMINRATE = row.Table.Columns.Contains("ELITEMINRATE") ? row["ELITEMINRATE"]?.ToString() : null,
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
        //Ledger/GetReceiptdetail?groupcode=INDGI&regno=1&paidins=2
        #region GetReceiptdetail
        [HttpGet]
        [Route("GetReceiptdetail")]
        public IHttpActionResult GetReceiptdetail(string groupcode, string regno, string paidins)
        {
            try
            {
                string strSql = "GET_RECEIPT_DET";
                var parameters = new SqlParameter[]
                {
                new SqlParameter("@GROUPCODE", groupcode),
                new SqlParameter("@REGNO", regno),
                new SqlParameter("@INS", paidins)
                };

                var dataTable = G_Obj.GetSP_ExecSqlQry(strSql, G_Obj.Cn, parameters, null);

                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(System.Net.HttpStatusCode.BadRequest, "Data not Found.");
                }

                var receiptDetails = dataTable.AsEnumerable().Select(row => new ReceiptDetail
                {
                    Account = row.Field<string>("ACCOUNT"),
                    RDate = Convert.ToString(row["RDATE"]),
                    TranId = Convert.ToString(row["TRANID"]),
                    PaymentId = Convert.ToString(row["PAYMENTID"]),
                    ModePay = Convert.ToString(row["MODEPAY"]),
                    ReceiptNo = Convert.ToString(row["RECEIPTNO"]),
                    Instalment = row["INSTALLMENT"] != DBNull.Value? Convert.ToInt32(row["INSTALLMENT"]): 0,
                    Amount = row["AMOUNT"] != DBNull.Value? Convert.ToDecimal(row["AMOUNT"]): 0,
                    Weight = row["WEIGHT"] != DBNull.Value? Convert.ToDecimal(row["WEIGHT"]): 0,
                    MobileNo = row.Field<string>("UMOBILENO")
                }).ToList();

                return Ok(receiptDetails);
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

    }
        #endregion

}