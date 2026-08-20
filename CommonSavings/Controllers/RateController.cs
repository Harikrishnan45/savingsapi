using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Net;
using System.Web.UI.WebControls;
using static CommonSavings.Models.Modelclass;
using System.Text;

namespace CommonSavings.Controllers
{
    [RoutePrefix("GetRate")]   
    public class RateController : ApiController
    {
        private GlobalMethods _globalMethods = new GlobalMethods();
        StringBuilder stringBuilder= new StringBuilder();

        //#region GetGoldRate
        //[HttpGet]
        //[Route("GetRate")]
        //public async Task<IHttpActionResult> GetRate()
        //{
        //    try
        //    {  
        //        var _GoldRate = new GoldRate();
        //        using (var command = new SqlCommand("GETGOLDRATE", _globalMethods.Cn))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            if (_globalMethods.Cn.State != ConnectionState.Open)
        //                _globalMethods.Cn.Open();

        //            using (var reader = await command.ExecuteReaderAsync())
        //            {
        //                if (await reader.ReadAsync())
        //                {
        //                    _GoldRate.Grate = reader.IsDBNull(0) ? 0 : reader.GetDecimal(0);
        //                    _GoldRate.Srate = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1);
        //                }
        //            } 
        //        }
        //        return Ok(_GoldRate);
        //    }
        //    catch (Exception Ex)
        //    {
        //        return Content(HttpStatusCode.BadRequest, InternalServerError(ex));
        //    }
        //}
        //#endregion


        //Checked and Verified--JP
        #region GetGoldRate
        //GetRate/GetRate
        [HttpGet]
        [Route("GetRate")]
        public IHttpActionResult GetRate()   
        {
            try
            {
                string strSql = "GETGOLDRATE";
                var dataTable = _globalMethods.GetSP_ExecSqlQry(strSql, _globalMethods.Cn, null, null);
                if (dataTable == null || dataTable.Rows.Count == 0)
                {
                    return Content(HttpStatusCode.NotFound, "No Records Found");
                }
                var record = dataTable.AsEnumerable().Select(row => new getrateclass
                {
                    //ALL SHOPS
                    goldrate = Convert.ToString(row["GRATE"]),
                    silverrate = Convert.ToString(row["SRATE"]),
                    //diamondrate = Convert.ToString(row["DRATE"]),
                    costid = Convert.ToString(row["COSTID"]),
                    UPTIME = Convert.ToString(row["UPTIME"])
                    //LKS
                    //goldrate = Convert.ToString(row["G22RATE"]),
                    //gold18krate = Convert.ToString(row["G18RATE"]),
                    //gold24krate = Convert.ToString(row["G24RATE"]),
                    //silverrate = Convert.ToString(row["SRATE"]),
                    //costid = Convert.ToString(row["COSTID"])
                }).ToList();
                return Ok(record);
            }
            catch (SqlException Ex)
            {
                return Content(HttpStatusCode.BadRequest, Ex.InnerException.Message);
            }
        }

        public class getrateclass
        {
            public string goldrate { get; set; }
            public string gold18krate { get; set; }
            public string gold24krate { get; set; }
            public string silverrate { get; set; }
            public string diamondrate { get; set; }
            public string costid { get; set; }
            public string UPTIME { get; set; }
        }
        #endregion

        #region Ratechart
        [HttpGet]
        [Route("GetRateChartValues")]
        public async Task<IHttpActionResult> GetRateChartValues(string spname)
        {
            try
            {
                var chartValues = new List<Getchartval>();
                using (var command=new SqlCommand(spname,_globalMethods.Cn))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    if (_globalMethods.Cn.State != ConnectionState.Open)
                        _globalMethods.Cn.Open();
                    using (var reader= await command.ExecuteReaderAsync())
                    {
                        while(await reader.ReadAsync())
                        {
                            var chartval = new Getchartval
                            {
                                days = reader.IsDBNull(0) ? null : reader.GetString(0),
                                Grate = reader.IsDBNull(1) ? 0 : reader.GetDecimal(1),
                                Srate = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                            };
                            chartValues.Add(chartval);
                        }
                    }
                }
                return Ok(chartValues);
            }
            catch(Exception Ex)
            {
                return Content(HttpStatusCode.BadRequest, Ex.InnerException.Message);
            }
        }

        #endregion




        #region UpdateRate

        [HttpPost]
        [Route("UpdateRate")]
        public async Task<int> UpdateRate([FromBody] rateupdate rateupdate)
        {
            try
            {
                stringBuilder.Append($"SELECT MAX(RATEGROUP) FROM RATEMAST");
                string result = _globalMethods.GetSqlValue(stringBuilder.ToString(), _globalMethods.Cn, null); 
                string strSql = "SP_INSERTRATE ";
                SqlParameter[] parameters =
                {
                new SqlParameter("@DATABASE", _globalMethods.savingsdb),
                new SqlParameter("@METALID", "G"),
                new SqlParameter("@RATEGROUP", result+1),
                new SqlParameter("@RATE", rateupdate.goldrate),
                new SqlParameter("@COSTID", rateupdate.costid),
                new SqlParameter("@DATE", DateTime.Now.ToString("yyyy-MM-dd")),
                };
                _globalMethods.SP_ExecSqlQry(strSql, _globalMethods.Cn, parameters, _globalMethods.Tran);
                _globalMethods.Tran.Commit();
                return 1;
            }

            catch (Exception Ex)
            {
                if (_globalMethods.Tran != null)
                {
                    _globalMethods.Tran.Rollback();
                }
                return 0;
            }
        }
        #endregion
    }
}
