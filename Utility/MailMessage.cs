using System;
using System.Linq;
using System.Net.Mail;
using System.Configuration;
using System.IO;
using System.Net;
using System.Web.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text.Json;

namespace Utility
{
    public class SmsResponse
    {
        public string result { get; set; }
        public string error { get; set; }
    }
    public class MailMessage
    {
        private string _mailServer;
        private static readonly HttpClient client = new HttpClient();

        #region mail class accessors

        public string Cc { get; set; }

        public string Bcc { get; set; }

        public string Body { get; set; }

        public bool IsBodyHtml { get; set; }


        public string Subject { get; set; }

        public string MailServer
        {
            get { return _mailServer ?? (_mailServer = "smtp.gmail.com"); }
            set { _mailServer = value; }
        }

        public string From { get; set; }

        public string To { get; set; }

        public string MailFormat { get; set; }

        public string Attachments { get; set; }

        public Exception MailException { get; set; }

        #endregion


        //public static string SendSms(string Url, string User, string password, decimal Mobile_Number, string Message, string MType, string templeteid)
        //{
        //    try
        //    {
        //        //http://bsms.entrolabs.com/v3/api.php?username=Healthurwealth&apikey=2c0c71ebd7a4b283b544&senderid=xxxxxxxx&templateid=xxxxxxxxxxxxx&mobile=xxxxxxxxx&message=xxxxxxxxxxxx
        //        //string stringpost = Url + "?username=" + User + "&password=" + password + "&to=" + Mobile_Number.ToString() + "&from=SNLHUW&message=" + Message;
        //        string stringpost = Url + "?username=" + User + "&apikey=" + password + "&senderid=SNLHUW&templateid=" + templeteid + "&mobile=" + Mobile_Number.ToString() + "&message=" + Message;

        //        WebRequest request = HttpWebRequest.Create(stringpost);
        //        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        //        Stream s = (Stream)response.GetResponseStream();
        //        StreamReader readStream = new StreamReader(s);
        //        string dataString = readStream.ReadToEnd();
        //        response.Close();
        //        s.Close();
        //        readStream.Close();

        //        return "";
        //    }
        //    catch (Exception ex)
        //    {
        //        return "";
        //    }
        //}
        //public static string SendOtpSms(string Url, string User, string password, decimal Mobile_Number, string Message, string MType, string templeteid)
        //{
        //    try
        //    {
        //        //http://bsms.entrolabs.com/v3/api.php?username=Healthurwealth&apikey=2c0c71ebd7a4b283b544&senderid=xxxxxxxx&templateid=xxxxxxxxxxxxx&mobile=xxxxxxxxx&message=xxxxxxxxxxxx
        //        //string stringpost = Url + "?username=" + User + "&password=" + password + "&to=" + Mobile_Number.ToString() + "&from=SNLHUW&message=" + Message;
        //        string stringpost = Url + "?username=" + User + "&apikey=" + password + "&senderid=SNLHUW&templateid=" + templeteid + "&mobile=" + Mobile_Number.ToString() + "&message=" + Message;

        //        WebRequest request = HttpWebRequest.Create(stringpost);
        //        HttpWebResponse response = (HttpWebResponse)request.GetResponse();
        //        Stream s = (Stream)response.GetResponseStream();
        //        StreamReader readStream = new StreamReader(s);
        //        string dataString = readStream.ReadToEnd();
        //        response.Close();
        //        s.Close();
        //        readStream.Close();

        //        return "";
        //    }
        //    catch (Exception ex)
        //    {
        //        return "";
        //    }
        //}

        public static async Task<bool> SendSmsAsync(string message, string mobile, string templateId)
        {
            var ApiUrl = ConfigurationManager.AppSettings["SmsGateway_Url"];
            var username = ConfigurationManager.AppSettings["SmsGateway_Username"];
            var senderId = ConfigurationManager.AppSettings["SmsGateway_SenderId"];
            var entityId = ConfigurationManager.AppSettings["SmsGateway_EntityId"];
            var apiKey = ConfigurationManager.AppSettings["SmsGateway_ApiKey"];
          
            try
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                var requestObj = new
                {
                    sendSMS = "1",
                    username = username,
                    sender_id = senderId,
                    msg = message,
                    mobile = mobile,
                    template_id = templateId,
                    entity_id = entityId,
                    apikey = apiKey
                };

                var json = JsonConvert.SerializeObject(requestObj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(ApiUrl, content);
                string resultContent = await response.Content.ReadAsStringAsync();

                var smsResponse = JsonConvert.DeserializeObject<SmsResponse>(resultContent);

                if (smsResponse.result == "success")
                {
                    Console.WriteLine("SMS sent successfully!");
                    return true;
                }
                else
                {
                    Console.WriteLine($"Failed to send SMS: {smsResponse.error}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send SMS: {ex.ToString()}");
                return false;
            }
        }

        public bool SendMailNeedhelp()
        {
            From = "deepureddy06@gmail.com";
            //From = "sudheerg38@gmail.com";

            To = "orders@healthurwealth.com";
            var msg = new System.Net.Mail.MailMessage();

            if (Body != null) msg.Body = Body;
            if (Cc != null)
            {
                msg.CC.Add(Cc);
                //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminEmail"].ToString());
                //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminBCCEmail"].ToString());
                msg.Bcc.Add(WebConfigurationManager.AppSettings["ordersbccemail"].ToString());
                //msg.Bcc.Add(WebConfigurationManager.AppSettings["ravibccemail"].ToString());
            }
            else
            {
                if (To != "orders@healthurwealth.com")
                {
                    //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminEmail"].ToString());
                    //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminBCCEmail"].ToString());
                    msg.Bcc.Add(WebConfigurationManager.AppSettings["ordersbccemail"].ToString());
                    //msg.Bcc.Add(WebConfigurationManager.AppSettings["ravibccemail"].ToString());
                }
            }

            if (To != null)
            {
                msg.To.Add(To);
            }
            else
            {
                msg.To.Add(WebConfigurationManager.AppSettings["AdminEmail"].ToString());
                if (msg.Bcc != null)
                {
                    msg.Bcc.Remove(msg.Bcc[0]);
                }
            }
            if (From != null) msg.From = (new MailAddress(From));

            if (Bcc != null) msg.Bcc.Add(Bcc);
            if (Subject != null) msg.Subject = Subject;

            msg.IsBodyHtml = IsBodyHtml;
            //set attachments here

            if (Attachments != null)
            {
                var delim = new[] { ',' };

                foreach (var data in Attachments.Split(delim).Select(sattach => new System.Net.Mail.Attachment(GetNewFileNamePath() + @"\" + sattach)))
                {
                    msg.Attachments.Add(data);
                }
            }
            Executesenmail(msg).Wait();
            return true;
        }

        static async Task<bool> Execute(string msg, string sub)
        {
            var apiKeyAS = Environment.GetEnvironmentVariable("Huwnew");
            var client = new SendGridClient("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");
            var from = new EmailAddress("deepureddy06@gmail.com", "");
            var subject = sub;
            var to = new EmailAddress("orders@healthurwealth.com", "Healthurwealth");
            var plainTextContent = "";
            var htmlContent = msg;
            var msgs = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
            var response = await client.SendEmailAsync(msgs);
            return true;
        }
        static async Task<bool> Executesenmail(System.Net.Mail.MailMessage msg)
        {
            var apiKeyAS = Environment.GetEnvironmentVariable("Huwnew");
            var client = new SendGridClient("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");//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
            var from = new EmailAddress("orders@healthurwealth.com", "Healthurwealth");
            var subject = msg.Subject;
            var tos = new List<EmailAddress>();
            var to = new EmailAddress(msg.To[0].ToString(), "");
            var Bcc = new EmailAddress("hyderabbu143@gmail.com", "");
            tos.Add(to);
            tos.Add(Bcc);
            var plainTextContent = "";
            var htmlContent = msg;
            var msgs = MailHelper.CreateSingleEmailToMultipleRecipients(from, tos, subject, plainTextContent, msg.Body);
            await client.SendEmailAsync(msgs);
            return true;
        }

        public bool SendMail()
        {
            From = Shared.GetFromMailId(Shared.fromMailId.info);
            //From = "sudheerg38@gmail.com";

            //To = "info@healthurwealth.com";
            var msg = new System.Net.Mail.MailMessage();

            if (Body != null) msg.Body = Body;
            if (Cc != null)
            {
                msg.CC.Add(Cc);
                //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminEmail"].ToString());
                //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminBCCEmail"].ToString());
                msg.Bcc.Add(WebConfigurationManager.AppSettings["ordersbccemail"].ToString());
                //msg.Bcc.Add(WebConfigurationManager.AppSettings["ravibccemail"].ToString());
            }
            else
            {
                if (To != "orders@healthurwealth.com")
                {
                    //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminEmail"].ToString());
                    //msg.Bcc.Add(WebConfigurationManager.AppSettings["AdminBCCEmail"].ToString());
                    msg.Bcc.Add(WebConfigurationManager.AppSettings["ordersbccemail"].ToString());
                    //msg.Bcc.Add(WebConfigurationManager.AppSettings["ravibccemail"].ToString());
                }
            }

            if (To != null)
            {
                msg.To.Add(To);
            }
            else
            {
                msg.To.Add(WebConfigurationManager.AppSettings["AdminEmail"].ToString());
                if (msg.Bcc != null)
                {
                    msg.Bcc.Remove(msg.Bcc[0]);
                }
            }
            if (From != null) msg.From = (new MailAddress(From));

            if (Bcc != null) msg.Bcc.Add(Bcc);
            if (Subject != null) msg.Subject = Subject;

            msg.IsBodyHtml = IsBodyHtml;
            //set attachments here

            if (Attachments != null)
            {
                var delim = new[] { ',' };

                foreach (var data in Attachments.Split(delim).Select(sattach => new System.Net.Mail.Attachment(GetNewFileNamePath() + @"\" + sattach)))
                {
                    msg.Attachments.Add(data);
                }
            }
            //var client = new SmtpClient(MailServer)
            //{
            //    UseDefaultCredentials = false,
            //    //Live Code
            //    //Credentials = new System.Net.NetworkCredential("orders@healthurwealth.com", "Sonal@123"),
            //    //Host = "relay-hosting.secureserver.net",
            //    //Host = "dedrelay.secureserver.net",
            //    //Port = 25,
            //    //Test Code
            //    Credentials = new System.Net.NetworkCredential("HealthUrWealth", "Sonal@123"),
            //    Host = "smtp.sendgrid.net",
            //    Port = 2525,
            //    EnableSsl = false
            //    //Credentials = new System.Net.NetworkCredential("HealthUrWealth", "Sonal@123"),
            //    //Host = "smtppro.zoho.in",
            //    //Port = 465,
            //    //EnableSsl = false
            //};


            //client.Send(msg);
            Executesenmail(msg);


            return true;
        }
        public void Example(string frommail,string tomail,string htmlcontent,string Subject,string APIKEY)
        {
            System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
            mail.To.Add(tomail);
            StringBuilder strResult = new StringBuilder();
            // strResult.Append("fsadfsafa");
            strResult.Append(htmlcontent);
            mail.From = new MailAddress(frommail);

            //("info@AspireGCC.com", "info@AspireGCC.com", System.Text.Encoding.UTF8);
            mail.Subject = Subject;

            mail.Body = strResult.ToString();

            mail.IsBodyHtml = true;

            SmtpClient SmtpMail = new SmtpClient();

            SmtpMail.Port = 587;
            SmtpMail.Host = "smtp.sendgrid.net";
            SmtpMail.Credentials = new System.Net.NetworkCredential("apikey", APIKEY);
            SmtpMail.EnableSsl = true;

            //Uri url = HttpContext.Current.Request.Url;
            //domain = url.AbsoluteUri.Replace(url.PathAndQuery, string.Empty);
            //string body = string.Empty;
            try
            {
                SmtpMail.Send(mail);
            }
            catch (SmtpException ex)
            {
                Exception ex2 = ex;
                string errorMessage = string.Empty;
                while (ex2 != null)
                {
                    errorMessage += ex2.ToString();
                    ex2 = ex2.InnerException;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string GetNewFileNamePath()
        {
#pragma warning disable 612,618
            {
                var filePath = ConfigurationSettings.AppSettings["MailFilePath"];
                // ReSharper disable NotResolvedInText
                if (filePath == null) throw new ArgumentNullException("filePath");
                // ReSharper restore NotResolvedInText
                return filePath;
            }
        }

        public bool DeleteSentFile()
        {
            if (Attachments != null)
            {
                var delim = new[] { ',' };
                foreach (var fi in from sattach in Attachments.Split(delim) where File.Exists(GetNewFileNamePath() + @"\" + sattach) select new FileInfo(GetNewFileNamePath() + @"\" + sattach))
                {
                    fi.Delete();
                }
            }
            return true;
        }

    }
}