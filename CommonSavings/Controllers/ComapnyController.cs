using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;

namespace CommonSavings.Controllers
{
    [RoutePrefix("Getcompany")]
    public class ComapnyController : ApiController
    {
        private GlobalMethods G_Obj = new GlobalMethods();
        StringBuilder _stringBuilder = new StringBuilder();

        //Checked and Verified--JP
        #region Getcompanydet
        [HttpGet]
        [Route("getcompany")]
        public IHttpActionResult getcompany()
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT B.COSTID,A.* FROM COMPANY A LEFT JOIN COSTCENTRE B ON A.COMPANYID=B.COMPANYID WHERE ISNULL(A.ACTIVE,'') = 'Y'");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new GetcompanyDet
                {
                    COSTID = row["COSTID"].ToString(),
                    CNAME = row["CNAME"].ToString(),
                    CADDRESS1 = row["CADDRESS1"].ToString(),
                    CADDRESS2 = row["CADDRESS2"].ToString(),
                    CADDRESS3 = row["CADDRESS3"].ToString(),
                    CADDRESS4 = row["CADDRESS4"].ToString(),
                    CPINCODE = row["CPINCODE"].ToString(),
                    CPHONE = row["CPHONE"].ToString(),
                    CEMAIL = row["CEMAIL"].ToString(),
                    DISPLAYORDER = row["DISPLAYORDER"].ToString(),
                    TWITTERID = row["TWITTERID"].ToString(),
                    FACEBOOKID = row["FACEBOOKID"].ToString(),
                    INSTAID = row["INSTAID"].ToString(),
                    YOUTUBEID = row["YOUTUBEID"].ToString(),
                    APPID = row["APPID"].ToString(),
                    SECRETKEY = row["SECRETKEY"].ToString(),
                    COMPANYID = row["COMPANYID"].ToString(),
                    WEBSITE = row["WEBSITE"].ToString(),
                    PLAYSTOREID = row["PLAYSTOREID"].ToString()
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }


        #endregion



        //Checked and Verified--JP--Not used
        #region UpdateUUID 
        [HttpPost]
        [Route("UpdateUUID")]
        public int UpdateUUID([FromBody] UniqueId uniqueId, string Mobileno = "", string Emailid = "")
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                _stringBuilder.Clear();
                if (string.IsNullOrEmpty(Mobileno) && string.IsNullOrEmpty(Emailid))
                {
                    throw new ArgumentException("UMOBILENO or Email must be provided.");
                }
                string whereClause = string.IsNullOrEmpty(Mobileno) ? $"EMAILID = '{Emailid}'" : $"UMOBILENO = '{Mobileno}'";
                _stringBuilder.AppendLine($"UPDATE USERDETAIL SET UUID = '{uniqueId.UUID}',TOKEN = '{uniqueId.TOKEN}' WHERE {whereClause}");
                G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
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



    }
}