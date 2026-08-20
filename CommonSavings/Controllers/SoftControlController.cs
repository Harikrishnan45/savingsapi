using Google.Apis.Util;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http;

namespace CommonSavings.Controllers
{
    [RoutePrefix("SoftControl")]
    public class SoftControlController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        GlobalMethods G_Obj = new GlobalMethods();

        #region GetSoftcontrol
        [HttpGet]
        [Route("GetSoftControl")]
        public string GetSoftControl(string ctlid)
        {
            try
            {
                string result = "";
                _stringBuilder.Clear();
                _stringBuilder.AppendLine($"SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID ='{ctlid}'");
                return result = G_Obj.GetSqlValue(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran).ToString();
            }
            catch (SqlException ex)
            {
                return ex.ToString();
            }
        }
        #endregion


        #region GetSoftcontrolVal
        [HttpGet]
        [Route("GetSoftcontrolVal")]
        public IHttpActionResult GetSoftcontrolVal(string value)
        {
            try
            {
                _stringBuilder.Clear();
                _stringBuilder.AppendLine($"SELECT CTLID,CTLTEXT,CTLNAME,CTLID FROM SOFTCONTROL WHERE CTLID ='{value}'");
                var res = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var result = res.Rows[0];
                var response = new
                {
                    CTLID = result["CTLID"].ToString(),
                    CTLTEXT = result["CTLTEXT"].ToString(),
                    CTLNAME = result["CTLNAME"].ToString(),
                };
                return Ok(response);

            }
            catch (SqlException Ex)
            {
                return Content(HttpStatusCode.NotFound, Ex.InnerException.Message);
            }

        }
        #endregion

        //SoftControl/updateRedeemOpt?groupcode=&regno=&redeemVal=
        #region UPDATEREDEEMTYPE
        [HttpGet]
        [Route("updateRedeemOpt")]
        public IHttpActionResult updateRedeemOpt(string groupcode, string regno,string redeemVal)
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                _stringBuilder.Clear();
                _stringBuilder.AppendLine($"UPDATE SCHEMEMAST SET REDEEMTYPE='{redeemVal}' WHERE GROUPCODE='{groupcode}' AND REGNO='{regno}'");
                G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                G_Obj.Tran.Commit();
                return Content(HttpStatusCode.OK, ($"{redeemVal} Updated Successfully"));
            }
            catch (SqlException Ex)
            {
                if (G_Obj.Tran != null)
                {
                    G_Obj.Tran.Rollback();
                }
                return Content(HttpStatusCode.NotFound, Ex.InnerException.Message);
            }
        }
        #endregion

        #region UpdateAppVersion
        [HttpPost]
        [Route("UpdateAppVersion")]
        public IHttpActionResult UpdateAppVersion(string appversion,string versiontype)
        {
            try
            {
                G_Obj.Tran = G_Obj.Cn.BeginTransaction();
                _stringBuilder.Clear();
                _stringBuilder.AppendLine($"UPDATE SOFTCONTROL SET CTLTEXT = '{appversion}' WHERE CTLID = '{versiontype}'");
                G_Obj.ExecSqlQry(_stringBuilder.ToString(), G_Obj.Cn, G_Obj.Tran);
                G_Obj.Tran.Commit();
                return Content(HttpStatusCode.Accepted, ($"{versiontype} Updated Successfully"));
            }
            catch (SqlException Ex)
            {
                if (G_Obj.Tran != null)
                {
                    G_Obj.Tran.Rollback();
                }
                return Content(HttpStatusCode.NotFound, Ex.InnerException.Message);
            }
        }
        #endregion
    }
}

