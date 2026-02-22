using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Web.Emails
{
    public interface IEmailSender
    {
        Task<bool> SendEmailAsync(string toEmail, string subject, string message);
        Task<bool> SendResetPasswordEmail(string toEmail, string fullName, string callBackUrl);
        Task<bool> SendCaseScheduleEmail(string toEmail, string fullName, Causelists.Common.DTO.ScheduleInfoEmailDTO model);
        Task<bool> NotifyCaseStatus(List<dto.Case> model);
        Task<bool> SendWelcomeEmail(string toEmail, string fullName);
        Task<bool> SendDailyCauseListEmail(string toEmail, string fullName, List<Causelists.Common.DTO.Case> model);
        //fluent.Models.SendResponse SendCaseScheduleEmail(string toEmail, string fullName, dynamic model);
        //bool TestEmail(string email, string subject, string message);
        //Task<fluent.Models.SendResponse> SendResetPasswordEmailAsync(string email, string fullName, string callBackUrl);
    }
}
