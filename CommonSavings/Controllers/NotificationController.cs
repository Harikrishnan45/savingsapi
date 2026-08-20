using CommonSavings.Controllers;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Helpers;
using System.Web.Http;
using System.Web.UI.WebControls.Expressions;
using static CommonSavings.Models.Modelclass;
using static Google.Apis.Requests.BatchRequest;
using HttpGetAttribute = System.Web.Http.HttpGetAttribute;
using Message = FirebaseAdmin.Messaging.Message;
using RouteAttribute = System.Web.Http.RouteAttribute;
using RoutePrefixAttribute = System.Web.Http.RoutePrefixAttribute;


namespace Savings.Controllers
{
    [RoutePrefix("Notification")]
    public class NotificationController : ApiController
    {
        StringBuilder _stringBuilder = new StringBuilder();
        private readonly FcmService _fcmService;
        GlobalMethods G_Obj = new GlobalMethods();
        string Cname = System.Configuration.ConfigurationManager.AppSettings["CNAME"].ToString();

        public NotificationController()
        {
            var projectID = System.Configuration.ConfigurationManager.AppSettings["projectID"].ToString();
            string credentialsPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "credentials", "firebase.json");
            _fcmService = new FcmService(projectID, credentialsPath);
        }

        //Checked and Verified--JP
        #region NotificationTrigger
        //Notification/NotificationTrigger?groupcode=indg&regno=1&amount=100&tempname=NOTIFICATION_MONTHENTRY
        [HttpGet]
        [Route("NotificationTrigger")]
        public async Task NotificationTrigger(string groupcode, string regno, decimal amount, string tempname)
        {
            try
            {
                string msg, Title = "";
                msg = G_Obj.GetSqlValue($"SELECT TEMPLATE_DESC FROM SMSTEMPLATE WHERE TEMPLATE_NAME = '{tempname}'", G_Obj.Cn, null);
                string deviceid = G_Obj.GetSqlValue($"SELECT B.TOKEN FROM SCHEMEMAST A LEFT JOIN USERDETAIL B ON A.UMOBILENO=B.MOBILENO WHERE A.GROUPCODE='{groupcode}' AND A.REGNO='{regno}'", G_Obj.Cn, null);
                Title = "Payment Notification";
                msg = msg.Replace("<PNAME>", G_Obj.GetSqlValue($"SELECT PNAME FROM SCHEMEMAST WHERE GROUPCODE='{groupcode}' AND REGNO='{regno}'", G_Obj.Cn, null));
                string getcount = (G_Obj.GetSqlValue($"SELECT COUNT(INSTALLMENT) FROM SCHEMETRAN WHERE GROUPCODE='{groupcode}' AND REGNO='{regno}' AND ISNULL(CANCEL,'')=''", G_Obj.Cn, null));
                if (getcount == "1")
                    getcount = getcount + "st";
                else if (getcount == "2")
                    getcount = getcount + "nd";
                else if (getcount == "3")
                    getcount = getcount + "rd";  
                else
                    getcount = getcount + "th";
                msg = msg.Replace("<INS>", getcount);
                msg = msg.Replace("<GROUPCODE>", groupcode);
                msg = msg.Replace("<REGNO>", regno.ToString());
                msg = msg.Replace("<AMOUNT>", amount.ToString());
                string Description = msg;
                await SendNotification2users(deviceid, Title, Description);
            }
            catch (Exception Ex)
            {
            }
        }


        #endregion
        #region LoginNotification
        //Notification/LoginNotification?token=&regno=1&template=
        [HttpGet]
        [Route("LoginNotification")]
        public async Task LoginNotification(string token, string template)
        {
            try
            {
                await SendNotification2users(token, "Welcome", template);
            }
            catch (Exception Ex)
            {
            }
        }


        #endregion

        //Checked and Verified--JP --INSERT NOTIFICATIONDATA
        //Notification/GetNotificationdata?Mobileno=9715166486
        #region GetNotificationdata
        [HttpGet]
        [Route("GetNotificationData")]
        public IHttpActionResult GetNotificationdata(string mobileno="")
        {
            try
            {
                
                _stringBuilder.Append($"SELECT TOP 500 TITLE,CAMPAIGN,MESSAGE,IMAGES,UPDATED FROM NOTIFICATIONDATA");
                if (!string.IsNullOrEmpty(mobileno))
                {
                    _stringBuilder.Append($"WHERE MOBILENO='{mobileno}' ORDER BY UPTIME DESC");
                }

                _stringBuilder.Append(" ORDER BY ROWID DESC");


                var response = G_Obj.GetSqlValue(_stringBuilder, G_Obj.Cn, null) as DataTable;
                var result = response.AsEnumerable().Select(a => new notificationlist
                {
                    title = a.Field<string>("TITLE"),
                    campaign = a.Field<string>("CAMPAIGN"),
                    message = a.Field<string>("MESSAGE"),
                    Imageurl = a.Field<string>("IMAGES"),
                    updated = a.Field<DateTime>("UPDATED").ToString("yyyy-MM-dd HH:mm:ss")
                }).ToList();
                return Ok(result);
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }




        #endregion

        //Checked and Verified--JP
        #region AutoReminderSMS
        //Notification/ReminderSMS
        [HttpGet]
        [Route("ReminderSMS")]
        public async Task<IHttpActionResult> ReminderSMS()
        {
            string msg = "";
            DataTable reminderdata = new DataTable();
            DataTable dtcomp = new DataTable();
            dtcomp = G_Obj.Getcname();
            reminderdata = G_Obj.GetReminderSMS();
            if (dtcomp.Rows.Count > 0)
            {
                if (reminderdata.Rows.Count > 0)
                {
                    for (int i = 0; i < reminderdata.Rows.Count; i++)
                    {
                        msg = G_Obj.GetSqlValue("SELECT TEMPLATE_DESC FROM SMSTEMPLATE WHERE TEMPLATE_NAME = 'SMS_REMINDER_SMS'", G_Obj.Cn, null);
                        string deviceid = reminderdata.Rows[i]["TOKEN"].ToString().Trim();
                        string Groupcode = reminderdata.Rows[i]["GROUPCODE"].ToString().Trim();
                        string Regno = reminderdata.Rows[i]["REGNO"].ToString().Trim();
                        string Title = "Payment Reminder";
                        msg = msg.Replace("<PNAME>", G_Obj.GetSqlValue("SELECT PNAME FROM SCHEMEMAST WHERE GROUPCODE='" + Groupcode + "' AND REGNO='" + Regno + "'", G_Obj.Cn, null));
                        string getcount = (G_Obj.GetSqlValue("SELECT COUNT(INSTALLMENT)+1 FROM SCHEMETRAN WHERE GROUPCODE='" + Groupcode + "' AND REGNO='" + Regno + "' AND ISNULL(CANCEL,'')=''", G_Obj.Cn, null));
                        if (getcount == "1")
                            getcount = getcount + "st";
                        else if (getcount == "2")
                            getcount = getcount + "nd";
                        else if (getcount == "3")
                            getcount = getcount + "rd";
                        else
                            getcount = getcount + "th";
                        msg = msg.Replace("<INS>", getcount);
                        msg = msg.Replace("<GROUPCODE>", Groupcode);
                        msg = msg.Replace("<REGNO>", Regno);
                        string Description = msg;

                        try
                        {
                            var response = await SendNotification2users(deviceid, Title, Description);
                            return Content(HttpStatusCode.Accepted, "Notification sent");
                        }
                        catch (Exception Ex)
                        {
                            return BadRequest(Ex.Message);
                        }
                    }
                }
            }
            return Content(HttpStatusCode.Accepted, "Notification sent");

        }
        #endregion

        //Checked and Verified--JP--Refer AdminPanel SOurce for Better Understanding
        //notification/SendNotification2allusers?Title=test&Body=test
        #region sendnotify
        [HttpGet]
        [Route("SendNotification2allusers")]
        public async Task<IHttpActionResult> SendNotification2allusers(string Title, string Body)
        {
            try
            {
                if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(Body))
                {
                    return BadRequest("Title or Body should not be empty.");
                }
                 
                string query = "SELECT TOKEN FROM USERDETAIL WHERE ISNULL(TOKEN,'')<>'' AND MOBILENO IN ('8838796158','9445623654')";
                //string query = "SELECT TOKEN FROM USERDETAIL WHERE ISNULL(TOKEN,'')<>''";
                DataTable dataTable = G_Obj.GetSqlData(query, G_Obj.Cn, G_Obj.Tran);

                var tokens = dataTable.AsEnumerable()
                                       .Select(s => s.Field<string>("TOKEN"))
                                       .ToList();

                if (!tokens.Any())
                {
                    return Ok(new { FailureCount = 0, SuccessCount = 0 });
                }

                int batchSize = 1000;
                int totalFailureCount = 0;
                int totalSuccessCount = 0;

                for (int i = 0; i < tokens.Count; i += batchSize)
                {
                    var tokenBatch = tokens.Skip(i).Take(batchSize).ToList();
                    var response = await _fcmService.addtofcmlist(tokenBatch, Cname);
                    //var response = await _fcmService.deletetofcmlist(tokenBatch, Cname);

                    totalFailureCount += response.FailureCount;
                    totalSuccessCount += response.SuccessCount;
                }

                if (totalSuccessCount > 0)
                {
                    var notificationResponse = await _fcmService.SendNotificationToAllusers(Title, Body);
                    return Ok("Notification sent successfully.");
                }

                return Ok("Error in Firebase JSON or Login Once Again to get token registered");
            }
            catch (Exception Ex)
            {
                return BadRequest(Ex.Message);
            }
        }
    


        [HttpGet]
        [Route("SendNotification2users")]
        public async Task<IHttpActionResult> SendNotification2users(string deviceToken, string Title, string Body)
        {

            if (string.IsNullOrEmpty(Title) || string.IsNullOrEmpty(Body))
            {
                return BadRequest("Title or Body should not be empty.");
            }

            var response = await _fcmService.SendNotification2users(deviceToken, Title, Body);

            if (response.IsSuccessStatusCode)
            {
                return Ok("Notification sent successfully.");
            }
            else
            {
                return Content(response.StatusCode, "Failed to send notification.");
            }
        }
        #endregion

    }

    public class FcmService
    {
        private string _projectId;
        private string _serviceAccountKeyPath;

        public FcmService(string projectId, string serviceAccountKeyPath)
        {
            _projectId = projectId;
            _serviceAccountKeyPath = serviceAccountKeyPath;

            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(new AppOptions()
                {
                    Credential = GoogleCredential.FromFile(_serviceAccountKeyPath),
                });
            }
        }

        public async Task<TopicManagementResponse> addtofcmlist(List<string> registrationTokens, string Cname)
        {
            var response = await FirebaseMessaging.DefaultInstance.SubscribeToTopicAsync(registrationTokens, Cname);
            return response;
        }

        public async Task<TopicManagementResponse> deletetofcmlist(List<string> registrationTokens, string Cname)
        {
            var response = await FirebaseMessaging.DefaultInstance.UnsubscribeFromTopicAsync(registrationTokens, Cname);
            return response;
        }


        public async Task<HttpResponseMessage> SendNotificationToAllusers(string title, string body)
        {
            try
            {
                string Cname = System.Configuration.ConfigurationManager.AppSettings["CNAME"].ToString();
                var message = new Message()
                {
                    Topic = Cname,
                    Notification = new Notification
                    {
                        Title = title,
                        Body = body
                    }
                };

                string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);

                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent($"Notification sent to all users: {Cname}")
                };
            }
            catch (Exception Ex)
            {
                return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent($"Error sending notification: {Ex.InnerException.Message}")
                };
            }
        }



        public async Task<string> GetAccessTokenAsync()
        {
            GoogleCredential credential;
            using (var stream = new FileStream(_serviceAccountKeyPath, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream).CreateScoped("https://www.googleapis.com/auth/firebase.messaging");
            }

            var token = await credential.UnderlyingCredential.GetAccessTokenForRequestAsync();
            return token;
        }

        public async Task<HttpResponseMessage> SendNotification2users(string deviceToken, string title, string body)
        {
            var accessToken = await GetAccessTokenAsync();

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var url = $"https://fcm.googleapis.com/v1/projects/{_projectId}/messages:send";

                string imageUrl = "";

                 var payload = new
                {
                    message = new
                    {
                        token = deviceToken,
                        notification = new
                        {
                            title,
                            body,
                            image = imageUrl
                        },
                        android = new
                        {
                            notification = new
                            {
                                title,
                                body,
                                image = imageUrl
                            }
                        },
                        apns = new
                        {
                            headers = new
                            {
                                apns_priority = "10"
                            },
                            payload = new
                            {
                                aps = new
                                {
                                    alert = new
                                    {
                                        title,
                                        body
                                    },
                                    sound = "default",
                                    mutableContent = 1 
                                },
                                fcm_options = new
                                {
                                    image = imageUrl
                                }
                            }
                        },
                        webpush = new
                        {
                            headers = new
                            {
                                Urgency = "high"
                            },
                            notification = new
                            {
                                title,
                                body,
                                image = imageUrl
                            }
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                return await client.PostAsync(url, content);
            }
        }






    }

}
