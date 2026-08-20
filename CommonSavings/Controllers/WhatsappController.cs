using CommonSavings.Controllers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

public class WhatsappController : ApiController
{
    SoftControlController sc = new SoftControlController();


    [HttpGet]
    [Route("Whatsapp/Aisensy")]
    public async Task<IHttpActionResult> SendAisensyMessage(string mobileno, string campaignName, string userName, string templateParams, string source = "API")
    {
        try
        {
            List<string> paramList = ParseTemplateParams(templateParams);
            var payload = new
            {
                apiKey = sc.GetSoftControl("AisensyApiKey"),
                //apiKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpZCI6IjY4NDE0YTAyNmFjMTgxMGMwNmFkNWJjOCIsIm5hbWUiOiJTcmluaXZhc2EgSmV3ZWxsZXJ5IiwiYXBwTmFtZSI6IkFpU2Vuc3kiLCJjbGllbnRJZCI6IjY4NDE0YTAyNmFjMTgxMGMwNmFkNWJjMyIsImFjdGl2ZVBsYW4iOiJGUkVFX0ZPUkVWRVIiLCJpYXQiOjE3NDkxMDkyNTB9.PwpJTxlJXmowB5SxIuyKFjuaFegn9eC1UgXbQrnhDg0",
                campaignName = campaignName,
                destination = mobileno,
                userName = userName,
                templateParams = paramList,
                source = source,
                media = new { },
                buttons = new List<object>(),
                carouselCards = new List<object>(),
                location = new { },
                attributes = new { },
                paramsFallbackValue = new { FirstName = "user" }
            };

            string jsonPayload = JsonConvert.SerializeObject(payload);
            string apiUrl = sc.GetSoftControl("AisensyURL");

            //string apiUrl = "https://backend.aisensy.com/campaign/t1/api/v2";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var request = (HttpWebRequest)WebRequest.Create(apiUrl);
            byte[] postData = Encoding.UTF8.GetBytes(jsonPayload);

            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = postData.Length;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(postData, 0, postData.Length);
            }

            using (var response = (HttpWebResponse)await request.GetResponseAsync())
            {
                string responseString;
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseString = await reader.ReadToEndAsync();
                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return Ok(new { success = true, response = responseString });
                }
                else
                {
                    return BadRequest($"Failed. Status: {response.StatusCode}, Response: {responseString}");
                }
            }
        }
        catch (WebException webEx)
        {
            string error = await ReadErrorResponse(webEx);
            return BadRequest($"API Error: {error}");
        }
        catch (Exception ex)
        {
            return InternalServerError(ex);
        }
    }


    [HttpGet]
    [Route("Whatsapp")]
    public async Task<IHttpActionResult> Whatsapp(string mobileno, string tempjson, string otp, string TemplateName)
    {
        try
        {
            JObject jsonObject = GetCleanJson(tempjson);

            jsonObject["to"] = mobileno;

            if (jsonObject["template"] == null)
                jsonObject["template"] = new JObject();

            jsonObject["template"]["name"] = TemplateName;

            var components = jsonObject["template"]["components"] as JArray;


            if (components != null)
            {
                foreach (JObject component in components)
                {
                    string type = component["type"]?.ToString();

                    if (type == "body")
                    {
                        var parameters = component["parameters"] as JArray;
                        if (parameters != null)
                        {
                            parameters.Clear();
                            parameters.Add(JObject.FromObject(new
                            {
                                type = "text",
                                text = otp
                            }));
                        }
                    }


                    if (type == "button" || type == "BUTTON")
                    {
                        var parameters = component["parameters"] as JArray;
                        if (parameters != null)
                        {
                            parameters.Clear();
                            parameters.Add(JObject.FromObject(new
                            {
                                type = "text",
                                text = otp
                            }));
                        }
                    }
                }
            }

            string finalJson = jsonObject.ToString(Formatting.None);

            var apiUrl = sc.GetSoftControl("WhatsappURL");
            var bearerToken = sc.GetSoftControl("WhatsappToken");

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var request = (HttpWebRequest)WebRequest.Create(apiUrl);
            byte[] postData = Encoding.UTF8.GetBytes(finalJson);

            request.Method = "POST";
            request.ContentType = "application/json";
            request.ContentLength = postData.Length;
            request.Headers.Add("Authorization", "Bearer " + bearerToken);


            using (var stream = request.GetRequestStream())
            {
                stream.Write(postData, 0, postData.Length);
            }


            using (var response = (HttpWebResponse)await request.GetResponseAsync())
            {
                string responseString;
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    responseString = await reader.ReadToEndAsync();
                }

                if (response.StatusCode == HttpStatusCode.OK ||
                    response.StatusCode == HttpStatusCode.Created)
                {
                    return Ok(new { success = true, response = responseString });
                }
                else
                {
                    return BadRequest($"Failed. Status: {response.StatusCode}, Response: {responseString}");
                }
            }
        }
        catch (WebException webEx)
        {
            string error = await ReadErrorResponse(webEx);
            return BadRequest($"API Error: {error}");
        }
        catch (Exception ex)
        {
            return InternalServerError(ex);
        }
    }


    private List<string> ParseTemplateParams(string templateParams)
    {
        var result = new List<string>();

        if (string.IsNullOrEmpty(templateParams))
            return result;

        try
        {
            var jArray = JArray.Parse(templateParams);
            foreach (var item in jArray)
            {
                result.Add(item.ToString());
            }
            return result;
        }
        catch
        {
            return new List<string>(templateParams.Split(','));
        }
    }

    public JObject GetCleanJson(string rawJsonFromDb)
    {
        if (string.IsNullOrWhiteSpace(rawJsonFromDb))
            throw new ArgumentException("Template JSON cannot be empty");


        if (rawJsonFromDb.StartsWith("\"") && rawJsonFromDb.EndsWith("\""))
        {
            rawJsonFromDb = rawJsonFromDb.Substring(1, rawJsonFromDb.Length - 2);
        }

        rawJsonFromDb = rawJsonFromDb.Replace("\\\"", "\"");

        rawJsonFromDb = rawJsonFromDb.Replace("\\r\\n", "")
                                     .Replace("\\n", "")
                                     .Replace("\\r", "")
                                     .Replace("\\t", "")
                                     .Replace("\r\n", "")
                                     .Replace("\n", "")
                                     .Replace("\r", "")
                                     .Replace("\t", "");

        return JObject.Parse(rawJsonFromDb);
    }

    private async Task<string> ReadErrorResponse(WebException webEx)
    {
        if (webEx.Response == null)
            return webEx.Message;

        try
        {
            using (var stream = webEx.Response.GetResponseStream())
            using (var reader = new StreamReader(stream))
            {
                return await reader.ReadToEndAsync();
            }
        }
        catch
        {
            return webEx.Message;
        }
    }
}

public class WhatsappRequest
{
    public string MobileNo { get; set; }
    public string TemplateName { get; set; }
    public List<string> Values { get; set; }
}

public class AisensyRequest
{
    public string MobileNo { get; set; }
    public string CampaignName { get; set; }
    public string UserName { get; set; }
    public List<string> TemplateParams { get; set; }
    public string Source { get; set; } = "API";
}