using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.Http;
using static CommonSavings.Models.Modelclass;

namespace CommonSavings.Controllers
{
    [RoutePrefix("MapLocation")]
    public class MapLocationController : ApiController
    {
        private GlobalMethods G_Obj = new GlobalMethods();
        StringBuilder _stringBuilder = new StringBuilder();

        //Checked and Verified--JP
        //GetMapLocation/GetMapLocation
        #region GetMapLocation
        [HttpGet]
        [Route("GetMapLocation")]
        public IHttpActionResult GetMapLocation() 
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT COSTNAME,ADDRESS1,ADDRESS2,ADDRESS3,CITY,STATE,PINCODE,PHONE,EMAILID,DISPLAYBY,LONGITUDE,LATITUDE FROM {G_Obj.savingsdb}..LOCATIONDETAIL");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new LocationDetails
                {
                    COSTNAME = row["COSTNAME"].ToString(),
                    ADDRESS1 = row["ADDRESS1"].ToString(),
                    ADDRESS2 = row["ADDRESS2"].ToString(),
                    ADDRESS3 = row["ADDRESS3"].ToString(),
                    CITY = row["CITY"].ToString(),
                    STATE = row["STATE"].ToString(),
                    PINCODE = row["PINCODE"].ToString(),
                    PHONE = row["PHONE"].ToString(), 
                    EMAILID = row["EMAILID"].ToString(),
                    LATITUDE = row["LATITUDE"].ToString(),
                    LONGITUDE = row["LONGITUDE"].ToString(),
                    DISPLAYBY = row["DISPLAYBY"].ToString(),
                }).ToList();
                return Ok(response);      
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        #endregion


        public class Branchnames
        {
            public string CITY { get; set; }

        }
        #region GetMapLocation
        [HttpGet]
        [Route("GetBranchName")]
        public IHttpActionResult GetBranchName()
        {
            try
            {
                _stringBuilder.AppendLine($"SELECT CITY FROM {G_Obj.savingsdb}..LOCATIONDETAIL");
                var _result = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var response = _result.AsEnumerable().Select(row => new Branchnames
                {
                    CITY = row["CITY"].ToString(),
                }).ToList();
                return Ok(response);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }

        #endregion

    }


}
    