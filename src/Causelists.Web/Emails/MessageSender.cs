using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Causelists.Common.AppSettings;
using System.Net.Mail;
using System.Net;
using fluent = FluentEmail.Core;
using FluentEmail.Smtp;
using FluentEmail.Core;
using System.Reflection;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using FluentEmail.Razor;
using System.Text;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Text.RegularExpressions;
using dto = Causelists.Common.DTO;
namespace Causelists.Web.Emails
{
    public class MessageSender : IEmailSender, ISmsSender
    {
        private readonly IOptions<AppSettings> _appSettings;
        private IHostingEnvironment _env;
        public MessageSender(IOptions<AppSettings> appSettings, IHostingEnvironment env)
        {
            _appSettings = appSettings;
            _env = env;
        }

        private SmtpClient GetSmtpClient()
        {
            var _emailSettings = _appSettings.Value.EmailSettings;
            SmtpClient smtpclient = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort);
            smtpclient.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
            smtpclient.EnableSsl = false;
            var smtpSenter = new SmtpSender(smtpclient);
            smtpSenter.UseSsl = false;
            return smtpclient;
        }
        private MailMessage GetMailMessage()
        {
            var _emailSettings = _appSettings.Value.EmailSettings;
            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(_emailSettings.FromEmail);
            mail.IsBodyHtml = true;
            return mail;
        }


        public async Task<bool> SendEmailAsync(string toEmail, string subject, string message)
        {
            try
            {
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);             
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist Support");
                var to = new EmailAddress(toEmail);                           
                var plainTextContent = Regex.Replace(message, "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, message);
                
                var response = await client.SendEmailAsync(msg);
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public Task SendSmsAsync(string number, string message)
        {
            // Plug in your SMS service here to send a text message.
            return Task.FromResult(0);
        }


        public async Task<bool>  SendResetPasswordEmail(string toEmail, string fullName, string callBackUrl)
        {
            try
            {
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Forgot Password ";
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist Support");
                var to = new EmailAddress(toEmail);

                //var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
                var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.html";
                var builder = new StringBuilder();
                using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
                {
                    builder.Append(SourceReader.ReadToEnd());
                }
                builder.Replace("{{0}}", fullName);
                builder.Replace("{{1}}", callBackUrl);
                var plainTextContent = Regex.Replace(builder.ToString(), "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, builder.ToString());
                var response = await client.SendEmailAsync(msg);
                if(response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> SendWelcomeEmail(string toEmail, string fullName)
        {
            try
            {
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Welcome Causelist !";
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist Support");
                var to = new EmailAddress(toEmail);

                //var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
                var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/welcome.html";
                var builder = new StringBuilder();
                using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
                {
                    builder.Append(SourceReader.ReadToEnd());
                }
                builder.Replace("{{0}}", fullName);
               
                var plainTextContent = Regex.Replace(builder.ToString(), "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, builder.ToString());

                var pathToFileAttachment = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/doc/CauselistUser.pdf";

                var bytes = File.ReadAllBytes(pathToFileAttachment);
                var file = Convert.ToBase64String(bytes);


                msg.AddAttachment("CauselistUser.pdf", file);
                var response = await client.SendEmailAsync(msg);
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }


        }

        /*Daily email for causelist. It will send email to lawyers for daily causelist */
        public async Task<bool> SendDailyCauseListEmail(string toEmail, string fullName, List<Causelists.Common.DTO.Case> model)
        {
            try
            {
                if (model == null|| model.Count()<= 0)
                {
                    return false;
                }
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Causelist";
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist");
                var to = new EmailAddress(toEmail, fullName);
                string textBody = " <h1>" + "Causelist for     " + fullName + "</h1>\n \n";
                textBody += "Hi " + fullName + ",\n\n";
                textBody += "<br> Here is the Causelist " +  "<br>";
                textBody += "<br>";
                textBody += "<table cellpadding='0' cellspacing='0' border='0'  width='1250'>"
                                                               + "<tr>"
                                                               + "<th align='left'> Previous Date </th>"
                                                               + "<th align='left'> Title </th>"
                                                               + "<th align='left'> Court </th>"
                                                               + "<th align='left'> Proceedings </th>"
                                                               + "<th align='left'> Next Date </th>"
                                                               + "</tr>";
                foreach (var caseInfo in model)
                {
                    textBody += "<tr> <td  width = '250'>" + caseInfo.CasePreviousDate?.ToString("MM/dd/yy") + " </td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseName + "</td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseCourtName + "</td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseProceeding + "</td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseNextDate?.ToString("MM/dd/yy") + " </td> ";
                    textBody += "</tr>";
                    textBody += "<tr> </tr>";
                    textBody += "<tr> </tr>";
                }
                textBody += "</table>";
                var plainTextContent = Regex.Replace(textBody, "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, textBody);
                var response = await client.SendEmailAsync(msg);
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
       /* */
        public async Task<bool> SendCaseScheduleEmail(string toEmail, string fullName, Causelists.Common.DTO.ScheduleInfoEmailDTO model)
        {
            try
            {              
                if(model== null)
                {
                    return false;
                }
                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Causelist cases status";
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist cases status");
                var to = new EmailAddress(toEmail, fullName);
                string textBody = " <h1>"+ "Status email for     " +  model?.DepartmentName + "</h1>\n \n";
                textBody += "Hi "+model?.DepartmentContactPerson +",\n\n";
                textBody += "<br> Here is the status of cases " + model?.DepartmentName + "<br>";
                textBody += "<br>";
                textBody += "<table cellpadding='0' cellspacing='0' border='0'  width='1250'>"
                                                               + "<tr>"
                                                               + "<th align='left'> Previous Date </th>"
                                                               + "<th align='left'> Title </th>"
                                                               + "<th align='left'> Court </th>"
                                                               + "<th align='left'> Proceedings </th>"
                                                               + "<th align='left'> Next Date </th>"
                                                               + "</tr>";
                foreach (var caseInfo in model.CaseInfo)
                {
                    textBody += "<tr> <td  width = '250'>" + caseInfo.CasePreviousDate?.ToString("MM/dd/yy") + " </td>";                 
                    textBody += "<td  width = '250'>" + caseInfo.CaseName + "</td>";                 
                    textBody += "<td  width = '250'>" + caseInfo.CaseCourtName + "</td>";                  
                    textBody += "<td  width = '250'>" + caseInfo.CaseProceeding + "</td>";                   
                    textBody += "<td  width = '250'>" + caseInfo.CaseNextDate?.ToString("MM/dd/yy") + " </td> ";                  
                    textBody += "</tr>";
                }
                textBody += "</table>";
                var plainTextContent = Regex.Replace(textBody, "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, textBody);
                var response = await client.SendEmailAsync(msg);
                if (response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> NotifyCaseStatus(List<dto.Case> model)
        {
            try
            {
                if (model == null ||  model.FirstOrDefault()?.CaseClient?.ClientEmail == null || model.FirstOrDefault()?.CaseClient?.ClientEmail.EmailValue == null)
                {
                    return false;
                }
                var toEmail = model.FirstOrDefault()?.CaseClient?.ClientEmail.EmailValue;
                var fullName = model.FirstOrDefault()?.CaseClient?.ClientName;

                if (toEmail== null)
                {
                    return false;
                }

                var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Causelist cases status";
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist cases status");
                var to = new EmailAddress(toEmail, fullName);
                string textBody = " <h1>" + "Status email for     " + fullName + "</h1>\n \n";
                textBody += "Hi " + fullName + ",\n\n";
                textBody += "<br> Here is the status of cases " + "<br>";
                textBody += "<br>";
                textBody += "<table cellpadding='0' cellspacing='0' border='0'  width='1250'>"
                                                               + "<tr>"
                                                               + "<th align='left'> Previous Date </th>"
                                                               + "<th align='left'> Title </th>"
                                                               + "<th align='left'> Court </th>"
                                                               + "<th align='left'> Proceedings </th>"
                                                               + "<th align='left'> Next Date </th>"
                                                               + "</tr>";

                foreach (var caseInfo in model)
                {
                    textBody += "<tr> <td  width = '250'>" + caseInfo.CasePreviousDate?.ToString("MM/dd/yy") + " </td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseName + "</td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseCourtName + "</td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseProceeding + "</td>";
                    textBody += "<td  width = '250'>" + caseInfo.CaseNextDate?.ToString("MM/dd/yy") + " </td> ";
                    textBody += "</tr>";
                }
                    textBody += "</table>";
                    var plainTextContent = Regex.Replace(textBody, "<[^>]*>", "");
                    var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, textBody);
                    var response = await client.SendEmailAsync(msg);
                    if (response.StatusCode == HttpStatusCode.Accepted)
                    {
                        return true;
                    }
                    return false;               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}


/* 
                 var _emailSettings = _appSettings.Value.EmailSettings;
                var sendGridSetting = _appSettings.Value.SendGridSettings;
                var apiKey = sendGridSetting.SendGridApiKey;
                var client = new SendGridClient(apiKey);
                var subject = "Forgot Password ";
                var from = new EmailAddress(_emailSettings.FromEmail, "Causelist Support");
                var to = new EmailAddress(toEmail);
                var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
                var builder = new StringBuilder();
                using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
                {
                    builder.Append(SourceReader.ReadToEnd());
                }
                builder.Replace("{{0}}", fullName);
                builder.Replace("{{1}}", callBackUrl);
                var plainTextContent = Regex.Replace(builder.ToString(), "<[^>]*>", "");
                var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, builder.ToString());
                var response = await client.SendEmailAsync(msg);
                if(response.StatusCode == HttpStatusCode.Accepted)
                {
                    return true;
                }
                return false;        
                 */

//using (SmtpClient smtpclient = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort))
//{
//    smtpclient.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
//    smtpclient.EnableSsl = false;
//    var smtpSenter = new SmtpSender(smtpclient);
//    smtpSenter.UseSsl = false;
//    fluent.Email.DefaultSender = smtpSenter;
//    fluent.Email.DefaultRenderer = new RazorRenderer();
//    return Email
//                 .From(_emailSettings.FromEmail, "Causelist case status ")
//                 .To(toEmail, fullName)
//                 .Subject("Causelist- case status email")
//                 .UsingTemplateFromFile($"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/HangFireEmail.cshtml", model)
//                 .Send();
//}

/*
                using (SmtpClient smtpclient = GetSmtpClient())
                {
                    using (var mailMessage = GetMailMessage())
                    {
                        mailMessage.To.Add(toEmail);
                        mailMessage.Subject = "Forgot Password ";
                        var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";
                        var builder = new StringBuilder();
                        using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
                        {
                            builder.Append(SourceReader.ReadToEnd());
                        }
                        builder.Replace("{{0}}", fullName);
                        builder.Replace("{{1}}", callBackUrl);
                        mailMessage.Body = builder.ToString();
                        smtpclient.Send(mailMessage);
                        return true;
                    }
                }
                */
/*
                    var _emailSettings = _appSettings.Value.EmailSettings;
                    using (SmtpClient smtpclient = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort))
                    {
                        smtpclient.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
                        smtpclient.EnableSsl = false;
                        var smtpSenter = new SmtpSender(smtpclient);
                        smtpSenter.UseSsl = false;
                        fluent.Email.DefaultSender = smtpSenter;
                        fluent.Email.DefaultRenderer = new RazorRenderer();
                        return await Email
                                     .From(_emailSettings.FromEmail, "Causelist ")
                                     .To(toEmail, fullName)
                                     .Subject("Causelist- ResetPassword")
                                     .UsingTemplateFromFile($"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.cshtml", new { FullName = fullName, CallbackUrl = callBackUrl })
                                     .SendAsync();                   
                    }      
                    */
//public async Task Execute(string email, string subject, string message)
//{
//    try
//    {


//        var _emailSettings = _appSettings.Value.EmailSettings;
//        using ( SmtpClient smtpclient = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort))
//        {
//            smtpclient.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
//            smtpclient.EnableSsl = false;
//            var smtpSenter = new SmtpSender(smtpclient);
//            smtpSenter.UseSsl = false;
//            fluent.Email.DefaultSender = smtpSenter;
//            fluent.Email.DefaultRenderer = new RazorRenderer();
//            var email1 = Email
//                         .From(_emailSettings.FromEmail, "Muhammad Nadeem nasir ")
//                         .To("m.nadeem.nasir@gmail.com", "bob")
//                         .Subject("hows it going bob")
//                         .UsingTemplateFromFile($"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.cshtml", new { FullName = "Nadeem", CallbackUrl = "http://causelist.info/" })
//                         .Send();


//        }
//    }
//    catch (Exception ex)
//    {
//        throw ex;
//    }
//}

// Plug in your email service here to send an email.
//Execute(email, subject, message).Wait();
//return Task.FromResult(0);
//public bool TestEmail(string email, string subject, string message)
//{
//    try
//    {
//         var d = Directory.GetCurrentDirectory();
//        var dd = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.cshtml";

//        var _emailSettings = _appSettings.Value.EmailSettings;
//        using (SmtpClient smtpclient = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort))
//        {
//            smtpclient.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
//            smtpclient.EnableSsl = false;
//            var smtpSenter = new SmtpSender(smtpclient);
//            smtpSenter.UseSsl = false;

//            MailMessage mail = new MailMessage();
//            mail.From = new MailAddress(_emailSettings.FromEmail);
//            mail.To.Add(email);
//            var builder = new BodyBuilder();
//            var pathToFile = $"{_env.ContentRootPath}/Views/Email/Index.cshtml";

//            //var pathToFile = $"{_env.ContentRootPath}/wwwroot/Templates/EmailTemplate/ResetPassword.cshtml";
//            using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
//            {
//                builder.HtmlBody = SourceReader.ReadToEnd();
//            }


//            string messageBody =  builder.HtmlBody.Replace("{0}", message);
//            messageBody = messageBody.Replace("{1}", "http://causelist.info/");
//            //string messageBody = string.Format(builder.HtmlBody,
//            //    message,
//            //    "http://causelist.info/"
//            //    );

//            //// A recipient must be specified
//            ////set the content 
//            mail.Subject = "This is an email";
//            mail.Body = messageBody;
//            mail.IsBodyHtml = true;
//            smtpclient.Send(mail);
//            //fluent.Email.DefaultSender = smtpSenter;
//            //fluent.Email.DefaultRenderer = new RazorRenderer();
//            //var email1 = Email
//            //             .From(_emailSettings.FromEmail, "Muhammad Nadeem nasir ")
//            //             .To(email, "bob")
//            //             .Subject("hows it going bob")
//            //             .UsingTemplateFromFile($"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/ResetPassword.cshtml", new { FullName = "Nadeem", CallbackUrl = "http://causelist.info/" })
//            //             .Send();

//            return true;
//        }
//    }


//    catch (Exception ex)
//    {
//        throw ex;
//    }

//}

//https://hassantariqblog.wordpress.com/2017/03/20/asp-net-core-sending-email-with-gmail-account-using-asp-net-core-services/
//https://stackoverflow.com/questions/41485101/implement-the-sendemailasync-inteface-and-send-email


//var pathToFile = _env.WebRootPath
//            + Path.DirectorySeparatorChar.ToString()
//            + "Templates"
//            + Path.DirectorySeparatorChar.ToString()
//            + "EmailTemplate"
//            + Path.DirectorySeparatorChar.ToString()
//            + "ResetPassword";

//var builder = new BodyBuilder();

//MailMessage mail = new MailMessage()
//{
//    From = new MailAddress(_emailSettings.FromEmail, "Muhammad Nadeem nasir ")
//};
//mail.To.Add(new MailAddress(email));
////mail.CC.Add(new MailAddress(_emailSettings.CcEmail));

//mail.Subject = "CauseList - " + subject;
//mail.Body = builder.ToString();
//mail.IsBodyHtml = true;
//mail.Priority = MailPriority.High;

//using (SmtpClient smtp = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort))
//{
//    smtp.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
//    //smtp.EnableSsl = false;
//    await smtp.SendMailAsync(mail);
//}

//.Body("yo dawg, sup?")
//.Send();
//.UsingTemplateFromEmbedded("Causelists.Web.Views.Email.Index.cshtml", new { },
//             this.GetType().GetTypeInfo().Assembly)
//  await email.SendAsync();

/*
MailMessage mail = new MailMessage()
{
    From = new MailAddress(_emailSettings.FromEmail, "Muhammad Nadeem nasir ")
};
mail.To.Add(new MailAddress(email));
//mail.CC.Add(new MailAddress(_emailSettings.CcEmail));

mail.Subject = "CauseList - " + subject;
mail.Body = message;
mail.IsBodyHtml = true;
mail.Priority = MailPriority.High;

using (SmtpClient smtp = new SmtpClient(_emailSettings.SecondayDomain, _emailSettings.SecondaryPort))
{
    smtp.Credentials = new NetworkCredential(_emailSettings.UsernameEmail, _emailSettings.UsernamePassword);
    //smtp.EnableSsl = false;
    await smtp.SendMailAsync(mail);
}
*/
