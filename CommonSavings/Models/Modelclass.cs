using CommonSavings.Controllers;
using Microsoft.Owin.BuilderProperties;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using static CommonSavings.Models.Modelclass;
using System.Web.Helpers;

namespace CommonSavings.Models
{
    public class Modelclass
    {
        #region LedgerControllerClass
        public class LiveSchemes
        {
            public string COSTID { get; set; }
            public string SCHEMEID { get; set; }
            public string SCHEMENAME { get; set; }
            public string GROUPCODE { get; set; }
            public string REGNO { get; set; }
            public string PNAME { get; set; }
            public string MOBILENO { get; set; }
            public string INSAMOUNT { get; set; }
            public string PAINDINS { get; set; }
            public string NOOFINS { get; set; }
            public string AMOUNT { get; set; }
            public string WEIGHT { get; set; }
            public string WEIGHTLEDGER { get; set; }
            public int MAXINSPERMONTH { get; set; }
            public int PAIDINSMONTH { get; set; }
            public string METALTYPE { get; set; }
            public string JOINDATE { get; set; }
            public string DUEDATE { get; set; }
            public string INSBY { get; set; }
            //KRS
            public string REDEEMTYPE { get; set; }
        }

        public class ledgerparams
        {
            public string groupcode { get; set; }
            public string regno { get; set; }
            public string mobileno { get; set; }
        }

        public class LedgerDet
        {
            public string INSTALLMENT { get; set; }
            public string RECEIPTNO { get; set; }
            public string RDATE { get; set; }
            public string RATE { get; set; }
            public string AMOUNT { get; set; }
            public string WEIGHT { get; set; }
            public string TOTAMOUNT { get; set; }
            public string TOTWEIGHT { get; set; }
            public string MODEPAY { get; set; }
            public string BONUS { get; set; }   
            public string WEIGHT_WITH_WASTAGE { get; set; }
            public string WEIGHT_WITHOUT_WASTAGE { get; set; }
            //KRS KRISHNA JEWELLERY ONLY
            public string ELITESCHEMEWEIGHT { get; set; }
            public string ELITESCHEMEMINRATE { get; set; }
        }

        public class ReceiptDetail
        {
            public string Account { get; set; }
            public string RDate { get; set; }
            public string TranId { get; set; }
            public string PaymentId { get; set; }
            public string ModePay { get; set; }
            public string ReceiptNo { get; set; }
            public int Instalment { get; set; }
            public decimal Amount { get; set; }   
            public decimal Weight { get; set; }
            public string MobileNo { get; set; }
        }


        public class getreceiptclass
        {
            public string account { get; set; }
            public string rdate { get; set; }
            public string tranid { get; set; }
            public string paymentid { get; set; }
            public string modepay { get; set; }
            public string receiptno { get; set; }
            public string instalment { get; set; }
            public string amount { get; set; }
            public string weight { get; set; }
            public string mobileno { get; set; }
        }
        #endregion

        #region PaymentGateway

        public class Schemepg
        {
            public string TRANID { get; set; }
            public DateTime TRANDATE { get; set; }
            public string GROUPCODE { get; set; }
            public int REGNO { get; set; }
            public int INSTALLMENT { get; set; }
            public decimal AMOUNT { get; set; }
            public decimal RATE { get; set; }
            public decimal WEIGHT { get; set; }
            public string RECEIPTNO { get; set; }
            public string RESULT { get; set; }
            public string STATUSCODE { get; set; }
            public string GENERATE { get; set; }
            public string PAYMENTID { get; set; }
            public string UPTIME { get; set; }
            public string ACTUALTIME { get; set; }
            public string ENTREFNO { get; set; }
            public string UMOBILENO { get; set; }
            public string SCHEMEID { get; set; }
            public string VERIFIED { get; set; }
            public string PNAME { get; set; }
            public string DOORNO { get; set; }
            public string ADDRESS1 { get; set; }
            public string ADDRESS2 { get; set; }
            public string AREA { get; set; }
            public string CITY { get; set; }
            public string STATE { get; set; }
            public string PINCODE { get; set; }
            public string MOBILE { get; set; }
            public string EMAIL { get; set; }
            public string BANKAMOUNT { get; set; }
            public string SYSTEMID { get; set; }
            public string COMPANYID { get; set; }
            public string SCHEME { get; set; }
            public string IDPROOF { get; set; }
            public string IDPROOFNO { get; set; }
            public string IDPROOFNO2 { get; set; }
            public string BANKNAME { get; set; }
            public string BRANCHNAME { get; set; }
            public string IFSCCODE { get; set; }
            public string ACCOUNTNUMBER { get; set; }
            public string APPVERSION { get; set; }
            public string EMPID { get; set; }
            public string DOB { get; set; } 
            public string DOA { get; set; } 
            public string PERSONALID { get; set; } 
            public string COSTID { get; set; } 
            public string METALTYPE { get; set; } 
            public string PGTYPE { get; set; } 
            public string NOMINEE { get; set; } 
            public string NOMINEERELATION { get; set; } 
            public string NOMINEEMOBILE { get; set; } 
            public string NOMINEEEMAIL { get; set; } 
            public string PREFEREDLOCATION { get; set; }
            public string SIGNATURE { get; set; }

        }
        public class CheckStatus
        {
            public string APPID { get; set; }
            public string SECRETKEY { get; set; }
            public string ORDERID { get; set; }
            public string RESULT { get; set; }
        }

        public class ChkPayments
        {
            public string Result { get; set; }
            public string TranId { get; set; }
            public string PaymentId { get; set; }
            public string PaymentMode { get; set; }
            public string GenerateBy { get; set; }
            public string Referenceid { get; set; }
        }

        public string Generatehash512(string text)
        {
            byte[] message = Encoding.UTF8.GetBytes(text);

            UnicodeEncoding UE = new UnicodeEncoding();
            byte[] hashValue;
            SHA512Managed hashString = new SHA512Managed();
            string hex = "";
            hashValue = hashString.ComputeHash(message);
            foreach (byte x in hashValue)
            {
                hex += String.Format("{0:x2}", x);
            }
            return hex;
        }


        public class ChkSchemepg
        {
            public string TRANID { get; set; }
            public string PERSONALID { get; set; }
            public DateTime TRANDATE { get; set; }
            public string GROUPCODE { get; set; }
            public int REGNO { get; set; }
            public int INSTALLMENT { get; set; }
            public decimal AMOUNT { get; set; }
            public decimal RATE { get; set; }
            public decimal WEIGHT { get; set; }
            public string RECEIPTNO { get; set; }
            public string RESULT { get; set; }
            public string STATUSCODE { get; set; }
            public string GENERATE { get; set; }
            public string PAYMENTID { get; set; }
            public DateTime UPTIME { get; set; }
            public DateTime ACTUALTIME { get; set; }
            public string ENTREFNO { get; set; }
            public string UMOBILENO { get; set; }
            public string SCHEMEID { get; set; }
            public string VERIFIED { get; set; }
            public string PNAME { get; set; }
            public string DOORNO { get; set; }
            public string ADDRESS1 { get; set; }
            public string ADDRESS2 { get; set; }
            public string AREA { get; set; }
            public string CITY { get; set; }
            public string STATE { get; set; }
            public string PINCODE { get; set; }
            public string MOBILE { get; set; }
            public string EMAIL { get; set; }
            public string BANKAMOUNT { get; set; }
            public string SYSTEMID { get; set; }
            public DateTime ANNIVERSARY_DATE { get; set; }
            public string NOMENI { get; set; }
            public string COMPANYID { get; set; }
            public string PAYMODE { get; set; }
            public string SCHEMECODE { get; set; }
            public string COSTID { get; set; }
        }
        public class custdet
        {
            public string Pname { get; set; }
            public int DOORNO { get; set; }
            public String ADDRESS1 { get; set; }
            public string AREA {  get; set; }
            public string CITY { get; set; }
            public string SATE { get; set; }
            public string COUNTRY { get; set; }
            public int PINCODE { get; set; }
            public string EMAIL { get; set; }
            public string GROUPCODE { get; set; }
            public int REGNO { get; set; }
            public DateTime TRANDATE { get; set; }
            public string TRANID { get; set; }

            public int MOBILE { get; set; }


        }
        #endregion

        #region JoinschemeControllerClass
        public class Schemes
        {
            public string COMPANYID { get; set; }
            private string Id { get; set; }
            public string SCHEMEID
            {
                get => Id;
                set
                {
                    Id = value;
                    GlobalMethods G_Obj = new GlobalMethods();
                    AMOUNT = new List<String>();

                    String Strsql = $" EXEC JOINSCHEME_GETINSAMT @SCHEMEID ='{value}'";
                    var Dt = G_Obj.GetSqlData(Strsql, G_Obj.Cn, G_Obj.Tran);
                    for (int i = 0; i < Dt.Rows.Count; i++)
                    {
                        AMOUNT.Add(Dt.Rows[i]["AMOUNT"].ToString());
                    }
                }
            }
            public string SCHEMENAME { get; set; }
            public string INSTALMENT { get; set; }
            public string WEIGHTLEDGER { get; set; }
            public string MAXINSPERMONTH { get; set; }
            public string METALTYPE { get; set; }
            public string GIFTMININS { get; set; }
            public string FREEINS { get; set; }
            public string FREEINSNO { get; set; }
            public string FREEINSCODE { get; set; }
            public List<string> AMOUNT { get; set; }
            public string SCHEMETYPE { get; set; }
            public string MAXAMTPERINS { get; set; }
            public string MULTIPLEAMT { get; set; }
            public string FIXEDINS { get; set; }
            public string VARIABLEINS { get; set; }
            public string IMAGES { get; set; }
            public string DESCRIPTION { get; set; }
        }

        public class binarydata
        {
            public string imagename { get; set; }
            public string imagebytes { get; set; }
            public string personalid { get; set; }
            public string imagetype { get; set; }
        }

        public class idproof
        {
            public string id { get; set; }
            public string Name { get; set; }
            public string display { get; set; }
        }

        public class bindgiftvc
        {
            public string groupcode { get; set; }
            public string regno { get; set; }
            public string actualamount { get; set; }
            public string giftvoucher { get; set; }
            public string giftcode { get; set; }
            public string rdate { get; set; }
            public string expirydate { get; set; }
        }


        public class costcentre
        {
            public string costid { get; set; }
            public string  costname{ get; set; }
            public string companyid { get; set; }
            //KRS 
            public string pgappid { get; set; }
            public string pgsecretkey { get; set; }
        }


        public class empdet
        {
            public string empid { get; set; }
            public string empname { get; set; }
        }

        public class postdetapprove
        {
            public string COSTID { get; set; }
            public string TITLE { get; set; }
            public string INITIAL { get; set; }
            public string PNAME { get; set; }
            public string DOORNO { get; set; }
            public string ADDRESS1 { get; set; }
            public string ADDRESS2 { get; set; }
            public string AREA { get; set; }
            public string CITY { get; set; }
            public string STATE { get; set; }
            public string COUNTRY { get; set; }
            public string PINCODE { get; set; }
            public string MOBILE { get; set; }
            public string EMAIL { get; set; }
            public string DOB { get; set; }
            public string ACTIVE { get; set; }
            public string APPVER { get; set; }
            public string IDPROOF { get; set; }
            public string IDPROOFNO { get; set; }
            public string IDPROOFNO2 { get; set; }
            public string BANKNAME { get; set; }
            public string BRANCHNAME { get; set; }
            public string IFSCCODE { get; set; }
            public string ACCOUNTNUMBER { get; set; }
            public string INSAMOUNT { get; set; }
            public string INSWEIGHT { get; set; }
            public string SCHEMEID { get; set; }
        }

        #endregion

        #region addexistingControllerclass
        public class addex
        {
            public string pname { get; set; }
            public string email { get; set; }
            public string otp { get; set; }
            public string mobileno { get; set; }
        }
        #endregion

        #region Maplocationcontrollerclass
        public class LocationDetails
        {
            public string COSTNAME { get; set; }
            public string ADDRESS1 { get; set; }
            public string ADDRESS2 { get; set; }
            public string ADDRESS3 { get; set; }
            public string CITY { get; set; }
            public string STATE { get; set; }
            public string PINCODE { get; set; }
            public string PHONE { get; set; }
            public string EMAILID { get; set; }
            public string LATITUDE { get; set; }
            public string LONGITUDE { get; set; }
            public string DISPLAYBY { get; set; }
            public string IMAGE { get; set; }
        }
        #endregion

        #region Notificationcontrollerclass
        public class notificationlist
        {
            public string title { get; set; }
            public string campaign { get; set; }
            public string message { get; set; }
            public string Imageurl { get; set; }
            public string updated { get; set; }
        }
        #endregion

        #region PaydueControllerClass
        public class MonthEntry
        {
            public string GROUPCODE { get; set; }
            public string REGNO { get; set; }
            public string RATE { get; set; }
            public string AMOUNT { get; set; }
            public string SCHEME { get; set; }
            public string WEIGHT { get; set; }
            public string INS { get; set; }
        }

        public class ReturnPostMonthEntry
        {
            public string RECEIPTNO { get; set; }
            public string ENTREFNO { get; set; }
        }

        public class LiveSchemes_PD
        {
            public string COSTID { get; set; }
            public string SCHEMEID { get; set; }
            public string SCHEMENAME { get; set; }
            public string GROUPCODE { get; set; }
            public string REGNO { get; set; }
            public string PNAME { get; set; }
            public string MOBILENO { get; set; }
            public string INSAMOUNT { get; set; }
            public string INSWEIGHT { get; set; }
            public string PAINDINS { get; set; }
            public string NOOFINS { get; set; }
            public string AMOUNT { get; set; }
            public string WEIGHT { get; set; }
            public string WEIGHTLEDGER { get; set; }
            public string ACTIVE { get; set; }
            public int MAXINSPERMONTH { get; set; }
            public int PAIDINSMONTH { get; set; }
            public decimal? PAIDWTMONTH { get; set; }
            public string SCHEMETYPE { get; set; }
            public string FIXEDINS { get; set; }
            public string VARINS { get; set; }
            public string DUEDATE { get; set; }
            public string JOINDATE { get; set; }
            public string INSBY { get; set; }
            public int PAIDINSPERDAY { get; set; }
            public string ISMULTIPLE { get; set; }
            public string MULTIPLEAMT { get; set; }
            public string METALTYPE { get; set; }
            public string REMARKS { get; set; }
            public string LOCKACTIVE { get; set; }
            public string REDEEMTYPE { get; set; }
            public string IMAGES { get; set; }
        }

        public class Getapprove
        {

            public string PNAME { get; set; }
            public string PERSONALID { get; set; }
            public string INSAMOUNT { get; set; }
            public string INSWEIGHT { get; set; }
            public string SCHEMEID { get; set; }
            public string SCHEMENAME { get; set; }
            public string APPROVED { get; set; }
            public string AREA { get; set; }
            public string CITY { get; set; }
            public string STATE { get; set; }
            public string COUNTRY { get; set; }
            public string PINCODE { get; set; }
            public string MOBILENO { get; set; }
            public string EMAIL { get; set; }
            public string VARIABLEINS { get; set; }
            public string WEIGHTLEDGER { get; set; }
            public string FIXEDINS { get; set; }
            public string REMARKS { get; set; }
        }

        public class getbonus
        {
            public double resultvalue { get; set; }
        }
        public class getbonusSchemeAmt
        {
            public double amount { get; set; }
            public double bonusamount { get; set; }
        }

        #endregion

        #region PGControllerclass

        public class Gettransdet
        {
            public string TRANID { get; set; }
            public string GROUPCODE { get; set; }
            public string REGNO { get; set; }
            public string INSTALLMENT { get; set; }
            public string AMOUNT { get; set; }
            public string RATE { get; set; }
            public string WEIGHT { get; set; }
            public string RECEIPTNO { get; set; }
            public string RESULT { get; set; }
            public string GENERATE { get; set; }
            public string PAYMENTID { get; set; }
            public string ENTREFNO { get; set; }
            public string DATE { get; set; }
            public string ROWID { get; set; }
        }
        #endregion


        #region RateControllerClass
        public class Getchartval
        {
            public string days { get; set; }
            public decimal Grate { get; set; }
            public decimal Srate { get; set; }
        }

        public class GoldRate
        {
            public decimal Grate { get; set; }
            public decimal Srate { get; set; }
        }
        #endregion

        #region UsermasterControllerClass
        public class UserSignupModel
        {
            public string Pname { get; set; }
            public string Mobile { get; set; }
            public string Email { get; set; }
            public string Pwd { get; set; }
        }

        public class UniqueId
        {
            public string UUID { get; set; }
            public string TOKEN { get; set; }
        }

        public class Userdet
        {
            public string UMOBILENO { get; set; }
            public string PNAME { get; set; }
            public string DOORNO { get; set; }
            public string ADDRESS1 { get; set; }
            public string ADDRESS2 { get; set; }
            public string AREA { get; set; }
            public string CITY { get; set; }
            public string STATE { get; set; }
            public string PINCODE { get; set; }
            public string EMAILID { get; set; }
            public string UUID { get; set; }
            public string COUNTRY { get; set; }
        }
        public class BankDet
        {
            
            public string PNAME { get; set; }
            public string BANKNAME { get; set; }
            public string BRANCHNAME { get; set; }
            public string IFSCCODE { get; set; }
            public string ACCOUNTNUMBER { get; set; }
        }

        public class getterms
        {
            public string terms { get; set; }
            public int displayorder { get; set; }
            public string metaltype { get; set; }
            public string termname { get; set; }
            public string termhead { get; set; }
            public string schemeid { get; set; }
        }

        public class FEEDBACK
        {
            public string MOBILE { get; set; }
            public string SUB { get; set; }
            public string MESSAGE { get; set; }
            public string SYSTEMID { get; set; }

        }


        public class Usermobdet
        {
            public string Deviceid { get; set; }
            public string token { get; set; }
            public string systemid { get; set; }

        }

        public class _Getimages
        {
            public string title { get; set; }
            public string description { get; set; }
            public string imagepath { get; set; }
            public string code { get; set; }
            public int rowid { get; set; }
        }
        #endregion

        #region CompanyControllerclass
        public class GetcompanyDet
        {
            public string CNAME { get; set; }
            public string CADDRESS1 { get; set; }
            public string CADDRESS2 { get; set; }
            public string CADDRESS3 { get; set; }
            public string CADDRESS4 { get; set; }
            public string CPINCODE { get; set; }
            public string CPHONE { get; set; }
            public string CEMAIL { get; set; }
            public string DISPLAYORDER { get; set; }
            public string PINTERESTID { get; set; }
            public string APPSTOREID { get; set; }
            public string TWITTERID { get; set; }
            public string LINKEDINID { get; set; }
            public string FACEBOOKID { get; set; }
            public string INSTAID { get; set; }
            public string YOUTUBEID { get; set; }
            public string APPID { get; set; }
            public string SECRETKEY { get; set; }
            public string COMPANYID { get; set; }
            public string COSTID { get; set; }
            public string PLAYSTOREID { get; set; }
            public string WEBSITE { get; set; }
        }
        #endregion

        #region
        public class rateupdate
        {
            public double goldrate { get; set; }
            public double silverrate { get; set; }
            public string costid { get; set; }
        }
        #endregion


    }

}

