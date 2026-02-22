using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Causelists.Models;
using Causelists.Common.AppSettings;
using Microsoft.Extensions.Options;
using Causelists.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using dto = Causelists.Common.DTO;
using Causelists.Web.Emails;

namespace Causelists.Web.Controllers.WebControllers
{
    public class HomeController : BaseWebController
    {
        private readonly IOptions<AppSettings> _appSettings;
        private readonly INewsService _newsService;
        private readonly INewsLetterSubscriptionService _subscriptionService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly ILawyerService _lawyerService;
        private readonly IEmailSender _emailSender;
        public HomeController(IOptions<AppSettings> appSettings, INewsService newsService,
            INewsLetterSubscriptionService subscriptionService,
            UserManager<CauselistsIdentityUser> userManager,
            ILawyerService lawyerService, IEmailSender emailSender) : base(userManager)
        {

            _appSettings = appSettings;
            var test = _appSettings.Value.BaseUrls.Api;
            var con = _appSettings.Value.DataBaseSettings.ConnectionString;
            this._userManager = userManager;
            _newsService = newsService;
            _subscriptionService = subscriptionService;
            _lawyerService = lawyerService;
            this._emailSender = emailSender;
        }
        public IActionResult Index()
        {

           // this._emailSender.SendWelcomeEmail("m.nadeem.nasir@gmail.com", "First email");

            return View();
        }

        [HttpGet]
        [ResponseCache(Duration = 1800)]
        public IActionResult About()
        {
         

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }


        
        [HttpGet]
        public IActionResult Search()
        {

            var result = this._lawyerService.SearchLawyer("lahore").Result;
            return View(result);
        }

        [ResponseCache(Duration = 1800)]
        [HttpGet]
        public IActionResult CaseSearch()
        {         
            return View();
        }

        [ResponseCache(Duration = 1800)]
        [HttpPost]
        public IActionResult CaseSearch(string phoneNumber)
        {
            return View();
        }

        [HttpPost]
        public IActionResult Search(string city)
        {
            var result = this._lawyerService.SearchLawyer(city).Result;
            return View(result);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

