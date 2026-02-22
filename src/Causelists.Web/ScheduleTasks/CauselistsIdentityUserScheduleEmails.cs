using Causelists.Service.Interfaces;
using Causelists.Web.Emails;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Web.ScheduleTasks
{
    public class CauselistsIdentityUserScheduleEmails : ICauselistsIdentityUserScheduleEmails
    {
        public readonly ILawyerService lawyerService;
        private readonly IEmailSender _emailSender;
        public CauselistsIdentityUserScheduleEmails(ILawyerService lawyerService, IEmailSender emailSender)
        {
            this.lawyerService = lawyerService;
            this._emailSender = emailSender;
        }


        public async Task<bool> Before15days()
        {
            var lawyerList = await this.lawyerService.GetLawyersNearToExpireDate(15);
            var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/trialexpiration.html";
            var builder = new StringBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
            {
                builder.Append(SourceReader.ReadToEnd());
            }
            foreach (var userInfo in lawyerList)
            {
                try
                {
                    var builderToSend = new StringBuilder(builder.ToString());
                    builderToSend.Replace("{{0}}", userInfo.LawyerName);
                    await this._emailSender.SendEmailAsync(userInfo.Email, "Causelist app subscription expiration reminder", builderToSend.ToString());
                }
                catch (Exception)
                {
                    continue;
                }
            }

            return true;
        }

        public async Task<bool> Before22days()
        {
            var lawyerList = await this.lawyerService.GetLawyersNearToExpireDate(22);
            var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/trialexpiration.html";
            var builder = new StringBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
            {
                builder.Append(SourceReader.ReadToEnd());
            }            
            foreach (var userInfo in lawyerList)
            {
                try
                {
                    var builderToSend = new StringBuilder(builder.ToString());
                    builderToSend.Replace("{{0}}", userInfo.LawyerName);                   
                    await this._emailSender.SendEmailAsync(userInfo.Email, " Causelist app subscription expiration reminder ", builderToSend.ToString());                    
                }
                catch (Exception)
                {
                    continue;
                }
            }

            return true;
        }

        public async Task<bool> Before7days()
        {
            var lawyerList = await this.lawyerService.GetLawyersNearToExpireDate(7);
            var pathToFile = $"{Directory.GetCurrentDirectory()}/wwwroot/Templates/EmailTemplate/trialexpiration.html";
            var builder = new StringBuilder();
            using (StreamReader SourceReader = System.IO.File.OpenText(pathToFile))
            {
                builder.Append(SourceReader.ReadToEnd());
            }
            foreach (var userInfo in lawyerList)
            {
                try
                {                  
                    var builderToSend = new StringBuilder(builder.ToString());
                    builderToSend.Replace("{{0}}", userInfo.LawyerName);
                    await this._emailSender.SendEmailAsync(userInfo.Email, "Causelist app subscription expiration reminder", builderToSend.ToString());
                }
                catch (Exception)
                {
                    continue;
                }
            }

            return true;
        }
    }

    public interface ICauselistsIdentityUserScheduleEmails
    {
        Task<bool> Before7days();
        Task<bool> Before15days();
        Task<bool> Before22days();
    }
}
