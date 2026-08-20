using Microsoft.Owin;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Http.Results;
using System.Web.Mvc;
using System.Xml.Linq;


namespace CommonSavings.Controllers
{
    public class GlobalMethods
    {
        SqlCommand Cmd;
        SqlDataAdapter Da;
        DataTable Dt;

        public SqlTransaction Tran;
        public SqlConnection Cn = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"].ToString());
        public string CnCostId = System.Configuration.ConfigurationManager.AppSettings["CnCostId"].ToString();
        public string savingsdb = System.Configuration.ConfigurationManager.AppSettings["SAVINGSDB"].ToString();
        public string EncrytionKey = System.Configuration.ConfigurationManager.AppSettings["GPASS"].ToString();
        public string appid = System.Configuration.ConfigurationManager.AppSettings["AppId"].ToString();
        public string salt = System.Configuration.ConfigurationManager.AppSettings["SALT"];
        public string princemid = System.Configuration.ConfigurationManager.AppSettings["PrinceJewelleryMID"];
        public string razorAppId = System.Configuration.ConfigurationManager.AppSettings["RAZORAPPID"];
        public string secretKey = System.Configuration.ConfigurationManager.AppSettings["RAZORSECRETKEY"];
        //APPID SECRETKEY FOR COSTID BASED
        public string razCHappid = System.Configuration.ConfigurationManager.AppSettings["CHappid"];
        public string razCHsecretkey = System.Configuration.ConfigurationManager.AppSettings["CHsecretkey"];
        public string razMYappid = System.Configuration.ConfigurationManager.AppSettings["MYappid"];
        public string razMYsecretkey = System.Configuration.ConfigurationManager.AppSettings["MYsecretkey"];
        //
        public string hdfcApiKey = System.Configuration.ConfigurationManager.AppSettings["HDFCAPIKEY"];
        public string hdfcapipwd = System.Configuration.ConfigurationManager.AppSettings["HDFCAPIKEY"];
        public string cashfreeAppId = System.Configuration.ConfigurationManager.AppSettings["CASHFREEAPPID"];
        public string cashfreesecretKey = System.Configuration.ConfigurationManager.AppSettings["CASHFREESECRETKEY"];
        public string TranDate;
        public string StrSql;
        public string cnnstr = System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"].ToString();
        public string VbCrLf = Environment.NewLine;
        public HttpResponseMessage response;
        public HttpClient client = new HttpClient();
        //SoftControlController sc = new SoftControlController();
        public GlobalMethods()
        {
            TranDate = getDate();
        }

        public string base64Encode(string sData)
        {
            try
            {
                byte[] encData_byte = new byte[sData.Length];

                encData_byte = System.Text.Encoding.UTF8.GetBytes(sData);

                string encodedData = Convert.ToBase64String(encData_byte);

                return encodedData;

            }
            catch (Exception Ex)
            {
                throw new Exception("Error in base64Encode" + Ex.InnerException.Message);
            }
        }

        public string base64Decode(string sData)
        {
            try
            {

                System.Text.UTF8Encoding encoder = new System.Text.UTF8Encoding();

                System.Text.Decoder utf8Decode = encoder.GetDecoder();

                sData = sData.Replace(' ', '+');

                byte[] todecode_byte = Convert.FromBase64String(sData);

                int charCount = utf8Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);

                char[] decoded_char = new char[charCount];

                utf8Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);

                string result = new String(decoded_char);

                return result;
            }
            catch (Exception Ex)
            {
                throw new Exception("Error in base64Decode" + Ex.InnerException.Message);
            }

        }


        public string Decrypt(string Pwd)
        {
            if (EncrytionKey.ToString() == "Y")
                return GpassVb.Class1.Decrypt(Pwd);
            else
                return base64Decode(Pwd);
        }
        public string Encrypt(string Pwd)
        {
            if (EncrytionKey.ToString() == "Y")
                return GpassVb.Class1.Encrypt(Pwd);
            else
                return base64Encode(Pwd);
        }

        public List<T> _ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }


        public string DataTableToJson(DataTable table)
        {
            string jsonString = "";
            jsonString = JsonConvert.SerializeObject(table);
            return jsonString;
        }
        public DataTable JsonToDataTble(string jsonString)
        {
            DataTable _dt = (DataTable)JsonConvert.DeserializeObject(jsonString, (typeof(DataTable)));
            return _dt;
        }

        public async Task<DataTable> SP_ExecSqlQry(string query, SqlConnection connection, SqlParameter[] parameters, SqlTransaction transaction)
        {
            using (var cmd = new SqlCommand(query, connection, transaction))
            {
                cmd.Parameters.AddRange(parameters);

                var dataTable = new DataTable();

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    await Task.Run(() => adapter.Fill(dataTable));
                }

                return dataTable;
            }
        }


        //public async Task ExecuteStoredProc(string storedProcName, SqlParameter[] parameters, SqlTransaction tran)
        //{
        //    using (var cmd = new SqlCommand(storedProcName, Cn, tran))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddRange(parameters);
        //        await cmd.ExecuteNonQueryAsync();
        //    }
        //}


        public DataTable GetSP_ExecSqlQry(string storedProcedure, SqlConnection connection, SqlParameter[] parameters, SqlTransaction transaction)
        {

            DataTable resultTable = new DataTable();
            using (SqlCommand command = new SqlCommand(storedProcedure, connection, transaction))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (parameters != null && parameters.Length > 0)
                {
                    command.Parameters.AddRange(parameters);
                }
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(resultTable);
                }
            }
            return resultTable;
        }





        public void ExecSqlQry(string _Str, SqlConnection _Cn, SqlTransaction _Tran)
        {
            if (_Cn.State != ConnectionState.Open)
            {
                _Cn.Open();
            }
            if (_Tran == null)
            {
                Cmd = new SqlCommand(_Str, _Cn);
            }
            else
            {
                Cmd = new SqlCommand(_Str, _Cn, _Tran);
            }
            Cmd.ExecuteNonQuery();
        }


        public string GetSqlValue(string _Str, SqlConnection _Cn, SqlTransaction _Tran)
        {
            if (_Cn.State != ConnectionState.Open)
            {
                _Cn.Open();
            }
            Cmd = new SqlCommand(_Str, _Cn, _Tran);
            Da = new SqlDataAdapter(Cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
            if (Dt.Rows.Count > 0)
            {
                return Dt.Rows[0][0].ToString();
            }
            else
            {
                return "";
            }
        }




        public DataTable GetDataTable(StringBuilder query, SqlConnection connection, SqlParameter[] parameters = null)
        {
            try
            {
                using (var cmd = new SqlCommand(query.ToString(), connection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    if (connection.State != ConnectionState.Open)
                        connection.Open();

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
            catch (Exception Ex)
            {
                throw new InvalidOperationException("Error executing SQL query.", Ex);
            }
        }




        public object _GetSqlValue(string query, SqlConnection connection, SqlTransaction transaction, params SqlParameter[] parameters)
        {
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection), "Connection cannot be null.");
            }

            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                try
                {
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(command);
                    DataTable resultTable = new DataTable();
                    dataAdapter.Fill(resultTable);
                    return resultTable;
                }
                catch (SqlException sqlEx)
                {
                    LogError(sqlEx);
                    throw new Exception("SQL Error executing command: " + sqlEx.InnerException.Message, sqlEx);
                }
                catch (Exception Ex)
                {
                    LogError(Ex);
                    throw new Exception("Error executing SQL command", Ex);
                }
            }
        }


        public void ExecSqlQry(string query, SqlConnection connection, SqlTransaction transaction, params SqlParameter[] parameters)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (connection.State != ConnectionState.Open)
                connection.Open();

            using (SqlCommand cmd = new SqlCommand(query, connection, transaction))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException sqlEx)
                {
                    LogError(sqlEx);
                    throw new Exception("SQL Error executing non-query: " + sqlEx.InnerException.Message, sqlEx);
                }
                catch (Exception Ex)
                {
                    LogError(Ex);
                    throw new Exception("Error executing SQL command", Ex);
                }
            }
        }



        public void LogError(Exception ex)
        {
            System.Diagnostics.EventLog.WriteEntry("Application", ex.ToString(), System.Diagnostics.EventLogEntryType.Error);
        }



        public DataTable GetDataTable(string query, SqlConnection connection, SqlTransaction transaction, params SqlParameter[] parameters)
        {
            DataTable dataTable = new DataTable();

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                if (parameters != null)
                {
                    command.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dataTable);
                }
            }

            return dataTable;
        }


        public DataTable GetSqlData(string _Str, SqlConnection _Cn, SqlTransaction _Tran)
        {
            if (_Cn.State != ConnectionState.Open)
            {
                _Cn.Open();
            }
            Cmd = new SqlCommand(_Str, _Cn, _Tran);
            Da = new SqlDataAdapter(Cmd);
            Dt = new DataTable();
            Da.Fill(Dt);
            return Dt;
        }


        public string getDate()
        {
            if (true)
            {
                StrSql = "SELECT CONVERT(SMALLDATETIME,CONVERT(VARCHAR(12),DATEADD(HOUR,12,DATEADD(MINUTE,30,GETDATE())),101))";
            }
            else
            {
                //StrSql = "SELECT CONVERT(SMALLDATETIME,CONVERT(VARCHAR(12),GETDATE(),101))";
            }
            return (GetSqlValue(StrSql, Cn, Tran));

        }
        public string GenerateUniqueOTP()
        {
            string otp;
            Random random = new Random();

            while (true)
            {
                otp = random.Next(100000, 999999).ToString();
                if (otp.Distinct().Count() == otp.Length)
                {
                    break;
                }
            }

            return otp;
        }

        public async Task<(string SmsResult, string OTP)> GenerateOTP(string Mobile, string Email, string OTP_Template)
        {
            string smsResult = null;
            string otp = string.Empty;
            otp = GenerateUniqueOTP();

            string Msg = OTP_Template.Replace("<OTP>", otp);

            if (!string.IsNullOrEmpty(Mobile) || (!string.IsNullOrEmpty(Email)))
            {
                WhatsappController dfv = new WhatsappController();
                //Mobile = "9715166486";
                smsResult = await SendSms(Mobile, Msg, "");
                await MailTemplate(Mobile, Email, Msg);
                //await dfv.Whatsapp(Mobile, OTP_Template,)
            }
            //string smsres = JsonConvert.DeserializeObject(smsResult).ToString();
            //return (smsres, otp);
            return ("", otp);
        }

        //hari commented on 24jan2026-kandalaa
        //public async Task<(string SmsResult, string OTP)> GenerateOTP(string Mobile, string Email, string OTP_Template)
        //{
        //    string smsResult = null;
        //    string otp = GenerateUniqueOTP();

        //    string Msg = OTP_Template.Replace("<OTP>", otp);

        //    if (!string.IsNullOrEmpty(Mobile) || !string.IsNullOrEmpty(Email))
        //    {
        //        smsResult = await SendSms(Mobile, Msg, "");
        //        await MailTemplate(Mobile, Email, Msg);
        //    }

        //    string parsedStatus = ParseSmsResponse(smsResult);

        //    return (parsedStatus, otp);
        //}
        //private string ParseSmsResponse(string smsResult)
        //{
        //    if (string.IsNullOrWhiteSpace(smsResult))
        //        return "failed";

        //    smsResult = smsResult.Trim();

        //    try
        //    {
        //        // 🔹 JSON check
        //        if (smsResult.StartsWith("{") || smsResult.StartsWith("["))
        //        {
        //            dynamic json = JsonConvert.DeserializeObject(smsResult);
        //            return json?.status ?? json?.Status ?? "unknown";
        //        }

        //        // 🔹 XML check
        //        if (smsResult.StartsWith("<"))
        //        {
        //            XDocument doc = XDocument.Parse(smsResult);
        //            return doc.Descendants("status").FirstOrDefault()?.Value ?? "unknown";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // log exception if needed
        //    }

        //    return "unknown";
        //}



        public async Task<string> MailTemplate(string Mobile, string EmailId, string msg)
        {
            SoftControlController sc = new SoftControlController();
            string Email = "";
            var logo = sc.GetSoftControl("APPLOGO");
            string E_mail = "";
            if (msg.Contains("&templateid"))
            {
                int index = msg.IndexOf("&templateid");
                msg = msg.Substring(0, index);
            }


            string result = "";
            result = result + "<!DOCTYPE html>";
            result = result + "<html>";
            result = result + "<head>";
            result = result + "<meta charset='utf-8' />";
            result = result + "<title></title>";
            result = result + "</head>";
            result = result + "<body style='float: left;'>";
            result = result + "<div id='invoiceholder' style='width: 100%;height: 100%;padding: 50px 0;'>";
            result = result + "<div id='invoice' class='effect2' style=' position: relative;margin: 0 auto;width: 700px;    background: #fff;'>";
            result = result + "<div id='invoice-top' style=' border-bottom: 2px solid #b58626;'>";
            result = result + "<div class='logo' style=' display: inline-block;    vertical-align: middle;    width: 110px;    overflow: hidden;'><img src='" + logo + "' alt='Logo' style=' width: 100%;' /></div>";
            result = result + "</div>";
            result = result + "<div id='invoice-mid' style=' min-height: 110px;'>";
            result = result + "<div id='message' style='margin-bottom: 30px;    display: block;'>";
            result = result + "<h2 style='font-weight:100;'>Dear Customer,</h2>";
            result = result + "<p style='text-align:inherit'>" + msg + "</p>";
            result = result + "</div>";
            result = result + "</div>";
            result = result + "</div>";
            result = result + "</div>";
            result = result + "</body>";
            result = result + "</html>";
            //string Email = "mahindram211@gmail.com";
            if (string.IsNullOrEmpty(EmailId))
            {
                Email = GetSqlValue("SELECT EMAILID FROM USERDETAIL WHERE MOBILENO='" + Mobile + "'", Cn, Tran);
            }
            else
            {
                Email = EmailId;
            }
            string Company = GetSqlValue("SELECT CNAME FROM COMPANY WHERE ACTIVE='Y'", Cn, Tran);
            SendingEmail(result, Company, Email);
            return result;

        }
        public void SendingEmail(string Body, string Subject, string Mailid)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(Mailid);
                String Qry = "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID ='COMP_EMAIL'";
                string frommail = GetSqlValue(Qry, Cn, Tran).ToString();
                Qry = "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID ='COMP_EMAIL_PWD'";
                string frompassword = GetSqlValue(Qry, Cn, Tran).ToString();

                //if (frompassword != "")
                //{
                //    frompassword = Decrypt(frompassword);
                //}
                if (frommail != "")
                {
                    //frommail = "broadcast@vummidi.com";
                    //string frompassword = "Fvc6MsWEexZH";
                    mail.From = new MailAddress(frommail);
                    mail.Subject = Subject;
                    mail.Body = Body;
                    mail.IsBodyHtml = true;
                    SmtpClient smtp = new SmtpClient();
                    smtp.Host = "smtp.gmail.com";
                    //smtp.Host = "smtppro.zoho.com";
                    smtp.Port = 587;
                    smtp.UseDefaultCredentials = false;
                    smtp.Credentials = new System.Net.NetworkCredential(frommail, frompassword);
                    smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    smtp.SendCompleted += (s, e) => { smtp.Dispose(); };
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
            catch (Exception err)
            {

            }
        }


        public string FeedbackMailTemplate(string Mobile, string msg)
        {
            if (msg.Contains("&templateid"))
            {
                int index = msg.IndexOf("&templateid");
                msg = msg.Substring(0, index);
            }
            string Groupcode = GetSqlValue("SELECT GROUPCODE+'-'+CONVERT(VARCHAR,REGNO) FROM SCHEMEMAST WHERE UMOBILENO='" + Mobile + "'", Cn, Tran);
            msg += "-" + Groupcode + "(" + Mobile + ")";
            string result = "";
            result = result + "<!DOCTYPE html>";
            result = result + "<html>";
            result = result + "<head>";
            result = result + "<meta charset='utf-8' />";
            result = result + "<title></title>";
            result = result + "</head>";
            result = result + "</head>";
            result = result + "</head>";
            result = result + "</head>";
            result = result + "</head>";
            result = result + "<body style='float: left;'>";
            result = result + "<div id='invoiceholder' style='width: 100%;height: 100%;padding: 50px 0;'>";
            result = result + "<div id='invoice' class='effect2' style=' position: relative;margin: 0 auto;width: 700px;    background: #fff;'>";
            result = result + "<div id='invoice-top' style=' border-bottom: 2px solid #b58626;'>";
            result = result + "<div class='logo' style=' display: inline-block;    vertical-align: middle;    width: 110px;    overflow: hidden;'><img src='http://chit.vummidi.com/api/images/logo.jpg' alt='Logo' style=' width: 100%;' /></div>";
            result = result + "</div>";
            result = result + "<div id='invoice-mid' style=' min-height: 110px;'>";
            result = result + "<div id='message' style='margin-bottom: 30px;    display: block;'>";
            //result = result + "<h2 style='font-weight:100;'>Dear Customer,</h2>";
            result = result + "<h2 style='font-weight:100;'>" + msg + "</h2>";
            //result = result + "<p style='text-align:inherit'>" + msg + "</p>";
            result = result + "</div>";
            result = result + "</div>";
            result = result + "</div>";
            result = result + "</div>";
            result = result + "</body>";
            result = result + "</html>";
            //string Email = GetSqlValue("SELECT EMAIL FROM USERMASTER WHERE MOBILENO='" + Mobile + "'", Cn, Tran);
            string Company = GetSqlValue("SELECT CNAME FROM COMPANY WHERE ACTIVE='Y'", Cn, Tran);
            //SendingEmail(result, Company+"- Feedback by Customer", "giritechnologies@gmail.com");
            SendingEmail(result, Company + "- Feedback by Customer", GetSoftControl("FEEDBACKMAILID"));
            return result;
        }
        public string GetSoftControl(string CTL)
        {
            string _CTL = CTL.Replace("'", "''");
            StrSql = "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID = '" + _CTL + "'";
            return GetSqlValue(StrSql, Cn, Tran);
        }

        public string gettmpurl(string CTL)
        {
            string _CTL = CTL.Replace("'", "''");
            StrSql = "SELECT IMAGEPATH FROM TEMPLATE WHERE NAME = '" + _CTL + "'";
            return GetSqlValue(StrSql, Cn, Tran);
        }

        public DataTable Getcname()
        {
            DataTable dt = new DataTable();
            StrSql = "SELECT CNAME FROM COMPANY WHERE ISNULL(NOTIFYAPPID,'')<>''";
            SqlCommand cmd = new SqlCommand(StrSql, Cn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }
        public DataTable GetReminderSMS()
        {
            DataTable dt = new DataTable();
            StrSql = "EXEC [REMINDER_SMS]";
            SqlCommand cmd = new SqlCommand(StrSql, Cn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }



        public List<T> ConvertDataTable<T>(DataTable dt)
        {
            List<T> data = new List<T>();
            foreach (DataRow row in dt.Rows)
            {
                T item = GetItem<T>(row);
                data.Add(item);
            }
            return data;
        }
        public T GetItem<T>(DataRow dr)
        {
            Type temp = typeof(T);
            T obj = Activator.CreateInstance<T>();

            foreach (DataColumn column in dr.Table.Columns)
            {
                foreach (PropertyInfo pro in temp.GetProperties())
                {
                    if (pro.Name == column.ColumnName)
                        pro.SetValue(obj, (dr[column.ColumnName] == DBNull.Value ? null : dr[column.ColumnName]), null);
                    else
                        continue;
                }
            }
            return obj;
        }
        public DataTable Get_SMS_Data(string TEMPLATE_NAME)
        {
            string result = "";
            DataTable dt = new DataTable();
            string Query = " SELECT TEMPLATE_DESC FROM  SMSTEMPLATE WHERE TEMPLATE_NAME = '" + TEMPLATE_NAME + "' ";
            SqlCommand cmd = new SqlCommand(Query, Cn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;

        }




        public async Task<string> SendSms(string mobileno, string msg, string password)
        {
            string responseJson = "SMS sending failed.";

            if (string.IsNullOrWhiteSpace(mobileno))
                return responseJson;

            //string dbmobileno = mobileno.StartsWith("91") ? mobileno : "91" + mobileno;

            // Determine the query based on the number format
            string Qry = mobileno.StartsWith("00")
                ? "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID ='SMS_INTERNATIONAL'"
                : "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID ='SMS_URL'";

            string smsurl = GetSqlValue(Qry, Cn, Tran)?.ToString();
            if (string.IsNullOrWhiteSpace(smsurl))
                return "SMS URL not found.";

            string qr1 = "SELECT CTLTEXT FROM SOFTCONTROL WHERE CTLID ='SMS_SENDERID'";
            string senderId = GetSqlValue(qr1, Cn, Tran)?.ToString() ?? "DEFAULTSENDER";

            try
            {
                if (smsurl.Contains("SMSAPI"))
                {
                    var smspayload = new
                    {
                         mobileno,
                        senderid = senderId,
                        smstemplate = msg
                    };

                    using (var httpClient = new HttpClient())
                    {
                        var jsonpayload = JsonConvert.SerializeObject(smspayload);
                        var content = new StringContent(jsonpayload, Encoding.UTF8, "application/json");

                        var response = await httpClient.PostAsync(smsurl, content).ConfigureAwait(false);
                        if (response.IsSuccessStatusCode)
                        {
                            responseJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        }
                        else
                        {
                            responseJson = $"HTTP POST failed: {response.StatusCode}";
                        }
                    }
                }
                else
                {
                    // Replace placeholders in URL
                    //smsurl = smsurl.Replace("<SMSTO>", Uri.EscapeDataString(mobileno));
                    //smsurl = smsurl.Replace("<SMSMSG>", Uri.EscapeDataString(msg));
                    smsurl = smsurl.Replace("<SMSTO>", mobileno);
                    smsurl = smsurl.Replace("<SMSMSG>", msg);

                    // Set TLS and connection settings
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    ServicePointManager.DefaultConnectionLimit = 4;
                    ServicePointManager.Expect100Continue = false;

                    WebRequest wrGETURL = WebRequest.Create(smsurl);
                    using (var response = await wrGETURL.GetResponseAsync().ConfigureAwait(false))
                    using (var objStream = response.GetResponseStream())
                    using (var reader = new StreamReader(objStream))
                    {
                        responseJson = await reader.ReadToEndAsync().ConfigureAwait(false);
                    }
                }
            }
            catch (Exception ex)
            {
                // Optionally log the exception
                responseJson = $"Exception occurred: {ex.Message}";
            }

            return responseJson;
        }




        public object GetSqlValue(StringBuilder query, SqlConnection connection, SqlParameter[] parameters)
        {
            try
            {
                using (var cmd = new SqlCommand(query.ToString(), connection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    if (connection.State != ConnectionState.Open)
                        connection.Open();
                    var dataAdapter = new SqlDataAdapter(cmd);
                    var dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    return dataTable;
                }
            }
            catch (Exception Ex)
            {
                throw new InvalidOperationException("Error executing SQL query.", Ex);
            }
        }




        public interface ITokenService
        {
            string GetToken();
            Task RefreshTokenAsync();
        }

        public class TokenService : ITokenService
        {
            private static string _token;
            private static DateTime _tokenExpiry;
            private readonly HttpClient _httpClient;
            private readonly string _username;
            private readonly string _password;

            public TokenService(HttpClient httpClient)
            {
                _httpClient = httpClient;
                _username = "1";
                _password = "1";
                Task.Run(() => RefreshTokenAsync()).Wait();
            }

            public string GetToken()
            {
                if (_token == null || DateTime.Now >= _tokenExpiry)
                {
                    Task.Run(() => RefreshTokenAsync()).Wait();
                }
                return _token;
            }

            public async Task RefreshTokenAsync()
            {
                var response = await _httpClient.PostAsync("https://localhost:44312/token", new FormUrlEncodedContent(new[]
                {
            new KeyValuePair<string, string>("username", _username),
            new KeyValuePair<string, string>("password", _password)
        }));

                response.EnsureSuccessStatusCode();

                var responseData = await response.Content.ReadAsStringAsync();
                var tokenResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<TokenResponse>(responseData);

                _token = tokenResponse.AccessToken;
                _tokenExpiry = DateTime.Now.AddHours(24);
            }

            private class TokenResponse
            {
                public string AccessToken { get; set; }
            }
        }

        public async Task<DataTable> GetSqlDataAsync(string query, SqlConnection connection, object parameters, SqlTransaction transaction = null)
        {
            using (var cmd = new SqlCommand(query, connection, transaction))
            {
                if (parameters != null)
                {
                    foreach (var prop in parameters.GetType().GetProperties())
                    {
                        var value = prop.GetValue(parameters, null);
                        cmd.Parameters.AddWithValue($"@{prop.Name}", value ?? DBNull.Value);
                    }
                }

                if (Cn.State == ConnectionState.Closed)
                {
                    Cn.Open();
                }
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    var dt = new DataTable();
                    dt.Load(reader);
                    return dt;
                }
            }
        }



        public async Task ExecSqlQryAsync(string query, SqlConnection connection, object parameters, SqlTransaction transaction = null)
        {
            using (var cmd = new SqlCommand(query, connection, transaction))
            {
                if (parameters != null)
                {
                    foreach (var prop in parameters.GetType().GetProperties())
                    {
                        var value = prop.GetValue(parameters, null);
                        cmd.Parameters.AddWithValue($"@{prop.Name}", value ?? DBNull.Value);
                    }
                }

                await connection.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }


        public object Get_SqlValue(string query, SqlConnection connection, Dictionary<string, object> parameters)
        {
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                if (parameters != null)
                {
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }
                }

                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }

                var result = cmd.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }


    }
}