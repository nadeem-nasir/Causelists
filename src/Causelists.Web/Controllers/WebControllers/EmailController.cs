using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Causelists.Web.Models.ManageViewModels;
using Causelists.Service.Interfaces;
using Causelists.Web.Emails;
using Causelists.Web.ScheduleTasks;

namespace Causelists.Web.Controllers.WebControllers
{
    public class EmailController : Controller
    {
        private readonly ICaseScheduleService _caseScheduleService;
        private readonly IEmailSender _emailSender;
        public readonly ILawyerService lawyerService;
        private ICauselistsIdentityUserScheduleEmails _causelistsIdentityUserScheduleEmails;
        public EmailController(ICaseScheduleService caseScheduleService, IEmailSender emailSender, ILawyerService lawyerService,
            ICauselistsIdentityUserScheduleEmails causelistsIdentityUserScheduleEmails)
        {
            this._caseScheduleService = caseScheduleService;
            this._emailSender = emailSender;
            this.lawyerService = lawyerService;
            this._causelistsIdentityUserScheduleEmails = causelistsIdentityUserScheduleEmails;
        }

        public IActionResult Index()
        {
             //this._causelistsIdentityUserScheduleEmails.Before7days();
            //var t1 = await this.lawyerService.GetLawyersNearToExpireDate(7);
            //var t2 = await this.lawyerService.GetLawyersNearToExpireDate(15);

            //var msg = string.Format(@"Dear {0} one month free trail of Causelist mobile application will be end soon. For continuslly services please 
            //                        pay your annual subscription charges of PKR: 4988 inclusive of taxes into the account mentioned in contact 
            //                         us window of application or as below.\r\n                                                            
            //                    Company name:ZM Technologies \r\n
            //                    Bank name:Allied bank limited \r\n
            //                    Branch code: 0688 \r\n
            //                    Account title:ZM Technologies \r\n
            //                    Account number:0010054967600016 \r\n\r\n
            //                    Best Regards\r\n\r\n
            //                    Causelist support team\r\n
            //                    info@causelist.info \r\n
            //                    support@causelist.info \r\n
            //                    phone: 03125290834\r\n", "Nadeem");

            //await this._emailSender.SendEmailAsync("m.nadeem.nasir@gmail.com", "causelist", msg);
            //var model = new ResetPasswordEmailViewModel();
            //model.FullName = "Nadeem";
            //model.CallbackUrl = "http://causelist.info/";


            return View();
        }

        public IActionResult HangFireEmail()
        {
            var model = this._caseScheduleService.GetAllByScheduleTypeAsync(1);
            this._emailSender.SendCaseScheduleEmail("m.nadeem.nasir@gmail.com", "Nadeem", model.FirstOrDefault());
            //var model = new ResetPasswordEmailViewModel();
            //model.FullName = "Nadeem";
            //model.CallbackUrl = "http://causelist.info/";
            return View(model.FirstOrDefault());
        }
    }
}