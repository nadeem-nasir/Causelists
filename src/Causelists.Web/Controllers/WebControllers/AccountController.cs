using Causelists.Common;
using Causelists.Common.AppSettings;
using Causelists.Common.CommonHelpers;
using Causelists.Common.Interfaces;
using Causelists.Models.AccountViewModels;
using Causelists.Service.Interfaces;
using Causelists.Web.Identity;
using Causelists.Web.Emails;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Wangkanai.Detection;
using dto = Causelists.Common.DTO;

namespace Causelists.Web.Controllers.WebControllers
{
    [Authorize]
    public class AccountController : BaseWebController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly SignInManager<CauselistsIdentityUser> _signInManager;
        private readonly ISecurityCodeService _securityCodeService;
        private readonly IClerckService _clerckService;
        private readonly ILawyerService _lawyerService;
        private readonly IClientService _clientService;
        private readonly INewsLetterSubscription _newsLetterSubscription;
        private readonly ILogger _logger;
        private readonly IIdentityUserTokensService _identityUserTokensService;
        private IOptions<AppSettings> _settings;
        private readonly IUserAgent _useragent;
        private readonly IDevice _device;
        private readonly IAntiforgery _antiforgery;
        private readonly IEmailSender _emailSender;
        public AccountController(UserManager<CauselistsIdentityUser> userManager,
            SignInManager<CauselistsIdentityUser> signInManager,
            ISecurityCodeService securityCodeService,
            ILawyerService lawyerService,
            IClientService clientService,
            INewsLetterSubscription newsLetterSubscription,
            ILoggerFactory loggerFactory,
            IOptions<AppSettings> settings,
            IIdentityUserTokensService identityUserTokensService,
            IClerckService clerckService,
            IDeviceResolver deviceResolver, IAntiforgery antiforgery, IEmailSender emailSender) : base(userManager)
        {

            this._userManager = userManager;
            this._signInManager = signInManager;
            this._logger = loggerFactory.CreateLogger<AccountController>();
            this._securityCodeService = securityCodeService;
            this._lawyerService = lawyerService;
            this._clientService = clientService;
            this._newsLetterSubscription = newsLetterSubscription;
            this._settings = settings;
            this._identityUserTokensService = identityUserTokensService;
            this._clerckService = clerckService;


            this._useragent = deviceResolver.UserAgent;
            this._device = deviceResolver.Device;
            _antiforgery = antiforgery;

            this._emailSender = emailSender;

        }
        /// <summary>
        /// return the view for registrations
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        // GET: /Account/Register
        [AllowAnonymous]
        [ResponseCache(Duration = 1800)]
        public ActionResult Register(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View(new RegisterViewModel());
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Registration([FromBody]RegisterViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    //validate duplicate email and phone 
                    var emailResult = await UserAlreadyExistsAsync(model.Email);
                    var phoneResult = await PhoneAlreadyExists(model.MobilePhoneNumber);

                    if (emailResult.Value != null && !(emailResult.Value.ToString().ToLower() == "true"))
                    {
                        AddErrors(model.Email, "Email already exists");
                        return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));

                    }
                    if (phoneResult.Value != null && !(phoneResult.Value.ToString().ToLower() == "true"))
                    {
                        AddErrors(model.MobilePhoneNumber, "Mobile phone number already exists");
                        return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));
                    }




                    //if (await _securityCodeService.ValidateSecurityCode(model.SecurityCode))
                    //{
                        //Roles 
                        var newUserRequest = new CauselistsIdentityUser();
                        newUserRequest.Email = model.Email;
                        newUserRequest.UserName = string.IsNullOrEmpty(model.MobilePhoneNumber) ? model.Email : model.MobilePhoneNumber;
                        newUserRequest.PhoneNumber = model.MobilePhoneNumber;
                    newUserRequest.ExpiryDateTime = System.DateTime.UtcNow.AddMonths(1);//await SetExpiryDateTimeByCodeType(model.SecurityCode);
                        newUserRequest.CreateDateTime = System.DateTime.UtcNow;
                        newUserRequest.UserChannel = model.UserChannel.ToString();
                        newUserRequest.IsDeletedDateTime = null;
                        var result = await _userManager.CreateAsync(newUserRequest, model.Password);
                        if (result.Succeeded)
                        {
                            //await _signInManager.SignInAsync(newUserRequest, isPersistent: false);
                            _logger.LogInformation(3, "User created a new account with password.");
                            var currentUser = await _userManager.FindByEmailAsync(model.Email);//maybe get from current context.

                        //await _securityCodeService.MarkSecurityCodeUsed(model.SecurityCode, currentUser.Id);

                            if (model.UserTypes == UserTypes.Lawyers)
                            {
                                var newLawyer = ToLawyerEntity(model, currentUser.Id);
                                await _lawyerService.InsertLawyerAsync(newLawyer);
                                await _userManager.AddToRoleAsync(currentUser, UserRoles.Lawyers.ToString());
                            }
                            else if (model.UserTypes == UserTypes.CorporateClients)
                            {
                                var newClient = ToClientEntity(model, currentUser.Id);
                                await _clientService.InsertClientAsync(newClient);
                                await _userManager.AddToRoleAsync(currentUser, UserRoles.CorporateClient.ToString());
                            }
                            if (model.NewsLetterSubscription)
                            {
                                var newsLetters = ToNewsLetterSubscriptionEntity(model);
                                await _newsLetterSubscription.InsertAsync(newsLetters);
                            }

                            //send email 
                            await _emailSender.SendWelcomeEmail(newUserRequest.Email, model.Name);

                            return StatusCode(StatusCodes.Status200OK);

                        }
                        else
                        {
                            AddErrors(result);
                        }
                    //}
                    //else
                    //{
                    //    AddErrors(model.SecurityCode, "Security code is not valid.");
                    //}
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));

                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
                //throw ex;
            }

            return StatusCode(StatusCodes.Status500InternalServerError, ModelState.Values.SelectMany(x => x.Errors));

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    //if (await _securityCodeService.ValidateSecurityCode(model.SecurityCode))
                    //{
                        //Roles 
                        var newUserRequest = new CauselistsIdentityUser();
                        newUserRequest.Email = model.Email;
                        newUserRequest.UserName = string.IsNullOrEmpty(model.MobilePhoneNumber) ? model.Email : model.MobilePhoneNumber;
                        newUserRequest.PhoneNumber = model.MobilePhoneNumber;
                        newUserRequest.ExpiryDateTime = System.DateTime.UtcNow.AddMonths(1);//await SetExpiryDateTimeByCodeType(model.SecurityCode);
                        newUserRequest.CreateDateTime = System.DateTime.UtcNow;
                        newUserRequest.UserChannel = model.UserChannel.ToString();
                        newUserRequest.IsDeletedDateTime = null;
                        var result = await _userManager.CreateAsync(newUserRequest, model.Password);
                        if (result.Succeeded)
                        {
                            //await _signInManager.SignInAsync(newUserRequest, isPersistent: false);
                            _logger.LogInformation(3, "User created a new account with password.");
                            var currentUser = await _userManager.FindByEmailAsync(model.Email);//maybe get from current context.

                        //await _securityCodeService.MarkSecurityCodeUsed(model.SecurityCode, currentUser.Id);

                            if (model.UserTypes == UserTypes.Lawyers)
                            {
                                var newLawyer = ToLawyerEntity(model, currentUser.Id);
                                await _lawyerService.InsertLawyerAsync(newLawyer);
                                await _userManager.AddToRoleAsync(currentUser, UserRoles.Lawyers.ToString());
                            }
                            else if (model.UserTypes == UserTypes.CorporateClients)
                            {
                                var newClient = ToClientEntity(model, currentUser.Id);
                                await _clientService.InsertClientAsync(newClient);
                                await _userManager.AddToRoleAsync(currentUser, UserRoles.CorporateClient.ToString());
                            }
                            if (model.NewsLetterSubscription)
                            {
                                var newsLetters = ToNewsLetterSubscriptionEntity(model);
                                await _newsLetterSubscription.InsertAsync(newsLetters);
                            }

                            //send email 
                            await _emailSender.SendWelcomeEmail(newUserRequest.Email, model.Name);


                            //if (_device.Type == DeviceType.Desktop)
                            //{
                                return RedirectToLocal("/Account/Login");
                            //}
                            //else
                            //{
                            //    return StatusCode(StatusCodes.Status200OK);
                            //    //return Json(new dto.ResponseData
                            //    //{
                            //    //    Code = "100",
                            //    //    Message = "Succeeded",
                            //    //    Data = null
                            //    //});
                            //}
                        }
                        else
                        {
                            AddErrors(result);
                        }
                    //}
                    //else
                    //{
                    //    AddErrors(model.SecurityCode, "Security code is not valid.");
                    //}
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
                //throw ex;
            }
            // If we got this far, something failed, redisplay form
            //if (_device.Type == DeviceType.Desktop)
            //{
                return View(model);
            //}
            //else
            //{
            //    return StatusCode(StatusCodes.Status500InternalServerError, ModelState.Values.SelectMany(x => x.Errors));
            //    //return Json(new dto.ResponseData
            //    //{
            //    //    Code = "200",
            //    //    Message = "Not Succeeded",
            //    //    Data = ModelState.Values.SelectMany(x => x.Errors)
            //    //});
            //}
        }

        /// <summary>
        /// return login view, only for web
        /// </summary>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [ResponseCache(Duration = 1800)]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            LoginViewModel model = new LoginViewModel();
            model.GrantType = "password";
            model.Email = "";
            model.Password = "";
            model.UserName = "";
            ViewBag.Settings = model;
            return View();
        }



        /// <summary>
        /// return Index view, only for web
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        public ActionResult Index()
        {

            return View();
        }
        /// <summary>
        /// forgot pssword view, only for web
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [ResponseCache(Duration = 1800)]
        public ActionResult ForgotPassword()
        {
            //await this._emailSender.TestEmail("m.nadeem.nasir@gmail.com", "First email", "testing testing ");
            return View();
        }

        /// <summary>
        /// Forgot Password from mobile device 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost("/Account/ForgotPassword", Name = "ForgotPassword")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPasswordAndriod([FromBody] ForgotPasswordViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (model.ClientId != _settings.Value.AppClient.ClientId || model.ClientSecret != _settings.Value.AppClient.ClientSecret)
                    {
                        return StatusCode(StatusCodes.Status400BadRequest, "invalid ClientId or ClientSecret");
                    }
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    if (user == null) //change if email confirm or not???
                    {
                        return StatusCode(StatusCodes.Status200OK, "Please check your email to reset your password");
                    }
                    var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: HttpContext.Request.Scheme);
                    var fullName = await GetUserFullName(user);
                    await _emailSender.SendResetPasswordEmail(model.Email, fullName, callbackUrl);
                    return StatusCode(StatusCodes.Status200OK, "Please check your email to reset your password");
                }
                return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
        }

        /// <summary>
        /// forgot password, for web 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
            // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPasswordWeb(ForgotPasswordViewModel model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);
                    if (user == null) //|| !(await _userManager.IsEmailConfirmedAsync(user))
                    {
                        // Don't reveal that the user does not exist or is not confirmed
                        return View(nameof(ForgotPasswordConfirmation));
                    }
                    // For more information on how to enable account confirmation and password reset please 
                    //visit http://go.microsoft.com/fwlink/?LinkID=532713
                    // Send an email with this link
                    var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: HttpContext.Request.Scheme);
                    var fullName = await GetUserFullName(user);
                    await _emailSender.SendResetPasswordEmail(model.Email, fullName, callbackUrl);
                    return View("ForgotPasswordConfirmation");

                }
                return View(model);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ex.Message);
            }
        }


        /// <summary>
        /// Forgot password confirmation for web
        /// </summary>
        /// <returns></returns>
        // GET: /Account/ForgotPasswordConfirmation
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }


        /// <summary>
        /// Reset password, only for web
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code = null)
        {
            return code == null ? View("Error") : View();
        }

        /// <summary>
        /// reset password for web and andriod
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            //if (_device.Type == DeviceType.Desktop)
            //{
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByNameAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction(nameof(AccountController.ResetPasswordConfirmation), "Account");
            }
            var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction(nameof(AccountController.ResetPasswordConfirmation), "Account");
            }
            AddErrors(result);
            return View();
            //}
            //else
            //{
            //    if (!ModelState.IsValid)
            //    {
            //        return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));

            //    }
            //    var user = await _userManager.FindByNameAsync(model.Email);
            //    if (user == null)
            //    {
            //        return StatusCode(StatusCodes.Status200OK, "Your password has been reset.Please log in");

            //    }
            //    var result = await _userManager.ResetPasswordAsync(user, model.Code, model.Password);
            //    if (result.Succeeded)
            //    {
            //        return StatusCode(StatusCodes.Status200OK, "Your password has been reset.Please log in");

            //    }
            //    AddErrors(result);
            //    return StatusCode(StatusCodes.Status200OK, "Your password has been reset.Please log in");

            //}
        }


        /// <summary>
        /// only for web. display confirmations message
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpGet("/Account/Logout", Name = "Logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return NoContent();
        }


        #region Helpers

        [AllowAnonymous]
        public async Task<JsonResult> UserAlreadyExistsAsync(string email)
        {
            var result = await _userManager.FindByEmailAsync(email);
            return Json(result == null);
        }

        [AllowAnonymous]
        public async Task<JsonResult> PhoneAlreadyExists(string mobilePhoneNumber)
        {
            if (!string.IsNullOrEmpty(mobilePhoneNumber))
            {
                var result = await _userManager.FindByNameAsync(mobilePhoneNumber);
                return Json(result == null);
            }
            return Json(true);
        }


        [AllowAnonymous]
        public async Task<JsonResult> ValidateSecurityCodeAsync(string securityCode)
        {
            var result = await _securityCodeService.ValidateSecurityCode(securityCode);

            return Json(result);
        }

        [Route("api/Account")]
        [HttpGet]
        public async Task<IActionResult> GetCurrentUserInfo()
        {
            var currentUser = await GetCurrentUserAsync();
            if (currentUser == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            dto.CurrentUserInfo retVal = new dto.CurrentUserInfo();
            retVal.CurrentUserEmail = currentUser.Email;
            retVal.CurrentUserId = currentUser.Id;
            retVal.CurrentUserName = currentUser.UserName;
            retVal.CurrentUserExpiryDateTime = currentUser.ExpiryDateTime;
            retVal.IsCurrentUserExpiry = currentUser.ExpiryDateTime >= System.DateTime.UtcNow ? false : true; //change it later??? //todo
            retVal.IsCurrentUserCorporateClient = IsCurrentUserCorporateClient(currentUser);
            retVal.IsCurrentUserLawyersOrClerk = IsCurrentUserLawyersOrClerk(currentUser);
            retVal.IsDisplayPurchaseMessage = (currentUser.ExpiryDateTime - System.DateTime.UtcNow).TotalDays <= 60 ? true : false;
            retVal.IsCurrentUserAdmin = IsCurrentUserAdmin(currentUser);
            if (IsCurrentUserLawyer(currentUser))
            {
                var lawyerinfo = await _lawyerService.GetLawyerByIdAsync(currentUser.Id);
                retVal.CurrentUserFullName = lawyerinfo?.LawyerName;
                //called the Safe Navigation Operator
            }
            else if (IsCurrentUserClerk(currentUser))
            {
                var clerck = await _clerckService.GetClerckByIdentityUserId(currentUser.Id);
                retVal.CurrentUserFullName = clerck.ClerckName;
            }
            else if (IsCurrentUserCorporateClient(currentUser))
            {
                var client = await this._clientService.GetClientByUserIdAsync(currentUser.Id);
                retVal.CurrentUserFullName = client?.ClientName;
            }
            return new ObjectResult(retVal); ;
        }

        [NonAction]
        private async Task<string> GetUserFullName(CauselistsIdentityUser currentUser)
        {
            string currentUserFullName = "";
            if (IsCurrentUserLawyer(currentUser))
            {
                var lawyerinfo = await _lawyerService.GetLawyerByIdAsync(currentUser.Id);
                currentUserFullName = lawyerinfo?.LawyerName;
                //called the Safe Navigation Operator
            }
            else if (IsCurrentUserClerk(currentUser))
            {
                var clerck = await _clerckService.GetClerckByIdentityUserId(currentUser.Id);
                if (clerck != null)
                {
                    currentUserFullName = clerck.ClerckName;
                }
            }
            else if (IsCurrentUserCorporateClient(currentUser))
            {
                var client = await this._clientService.GetClientByUserIdAsync(currentUser.Id);
                if (client != null)
                {
                    currentUserFullName = client?.ClientName;
                }
            }
            return currentUserFullName;
        }

        //UpdateUserPurchase
        /* update purchase */
        #region update purchase

        [HttpPost("api/Account", Name = "UpdateUserPurchase")]
        public async Task<IActionResult> UpdateUserPurchase([FromBody] dto.UpdateUserPurchaseInfo updateUserPurchaseInfo)
        {
            try
            {
                var currentUser = await GetCurrentUserAsync();
                if (currentUser == null || updateUserPurchaseInfo == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                IdentityResult identityResult = null;
                if (await _securityCodeService.ValidateSecurityCode(updateUserPurchaseInfo.SecurityCode))
                {
                    if (IsCurrentUserClerk(currentUser))
                    {
                        var clerk = await _clerckService.GetClerckByIdentityUserId(currentUser.Id);
                        if (clerk != null && clerk.LawyerId.HasValue)
                        {
                            var lawyer = await _userManager.FindByIdAsync(clerk.LawyerId.Value.ToString());
                            lawyer.ExpiryDateTime = lawyer.ExpiryDateTime.AddMonths(await SetExpiryDateTimeByCodeTypeInMonths(updateUserPurchaseInfo.SecurityCode));
                            identityResult = await _userManager.UpdateAsync(lawyer);
                            var clercksToUpdate = await this._clerckService.GetClerckAllByLawyerIdAsync(clerk.LawyerId.Value);
                            if (clercksToUpdate != null && clercksToUpdate.Count() > 0)
                            {
                                foreach (var clerck in clercksToUpdate)
                                {
                                    if (clerck.IdentityUserId.HasValue && clerck.IdentityUserId.Value > 0)
                                    {
                                        var clerkToUpdate = await _userManager.FindByIdAsync(clerck.IdentityUserId.ToString());
                                        clerkToUpdate.ExpiryDateTime = clerkToUpdate.ExpiryDateTime.AddMonths(await SetExpiryDateTimeByCodeTypeInMonths(updateUserPurchaseInfo.SecurityCode));
                                        identityResult = await _userManager.UpdateAsync(clerkToUpdate);
                                    }
                                }
                            }
                        }
                    }
                    else if (IsCurrentUserLawyer(currentUser))
                    {
                        //get the user
                        currentUser.ExpiryDateTime = currentUser.ExpiryDateTime.AddMonths(await SetExpiryDateTimeByCodeTypeInMonths(updateUserPurchaseInfo.SecurityCode));
                        identityResult = await _userManager.UpdateAsync(currentUser);
                        var clercks = await this._clerckService.GetClerckAllByLawyerIdAsync(currentUser.Id);
                        if (clercks != null && clercks.Count() > 0)
                        {
                            foreach (var clerck in clercks)
                            {
                                if (clerck.IdentityUserId.HasValue && clerck.IdentityUserId.Value > 0)
                                {
                                    var clerkToUpdate = await _userManager.FindByIdAsync(clerck.IdentityUserId.ToString());
                                    clerkToUpdate.ExpiryDateTime = clerkToUpdate.ExpiryDateTime.AddMonths(await SetExpiryDateTimeByCodeTypeInMonths(updateUserPurchaseInfo.SecurityCode));
                                    identityResult = await _userManager.UpdateAsync(clerkToUpdate);
                                }
                            }
                        }
                        //get the clercks and update the clerck
                    }
                    else if (IsCurrentUserCorporateClient(currentUser))
                    {
                        //get the user and update 
                        currentUser.ExpiryDateTime = currentUser.ExpiryDateTime.AddMonths(await SetExpiryDateTimeByCodeTypeInMonths(updateUserPurchaseInfo.SecurityCode));
                        identityResult = await _userManager.UpdateAsync(currentUser);
                    }
                    if (identityResult != null && identityResult.Succeeded)
                    {
                        await _securityCodeService.MarkSecurityCodeUsed(updateUserPurchaseInfo.SecurityCode, currentUser.Id);
                        return StatusCode(StatusCodes.Status200OK);
                    }
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion

        private async Task<DateTime> SetExpiryDateTimeByCodeType(string securityCode)
        {
            DateTime? retVal = null;
            var codeDetails = await _securityCodeService.GetSecurityCodeByCode(securityCode);
            if (!string.IsNullOrEmpty(codeDetails.SecurityCodeValue) && Enum.IsDefined(typeof(SecurityCodeTypes), codeDetails.SecurityCodeType))
            {
                var intVal = (int)((SecurityCodeTypes)Enum.Parse(typeof(SecurityCodeTypes), codeDetails.SecurityCodeType));
                retVal = System.DateTime.UtcNow.AddMonths(intVal);
            }
            return retVal.Value;
        }

        private async Task<int> SetExpiryDateTimeByCodeTypeInMonths(string securityCode)
        {
            int retVal = 0;
            var codeDetails = await _securityCodeService.GetSecurityCodeByCode(securityCode);
            if (!string.IsNullOrEmpty(codeDetails.SecurityCodeValue) && Enum.IsDefined(typeof(SecurityCodeTypes), codeDetails.SecurityCodeType))
            {
                retVal = (int)((SecurityCodeTypes)Enum.Parse(typeof(SecurityCodeTypes), codeDetails.SecurityCodeType));
            }
            return retVal;
        }


        /* methods for tokens*/
        #region token and refresh token

        [HttpPost]
        //[Route("api/Account/Token")]
        [AllowAnonymous]
        public async Task<IActionResult> Token([FromBody] LoginViewModel parameters)
        {
            if (parameters == null)
            {
                return Json(new dto.ResponseData
                {
                    Code = "901",
                    Message = "null of parameters",
                    Data = null
                });
            }
            //if (_device.Type != DeviceType.Mobile)
            //{
            parameters.ClientId = _settings.Value.AppClient.ClientId;
            parameters.ClientSecret = _settings.Value.AppClient.ClientSecret;
            //validate ClientId and ClientSecret
            var token = "RequestVerificationToken"; //todo??//HttpContext.Request.Headers["__RequestVerificationToken"];
            if (string.IsNullOrEmpty(token) && parameters.GrantType != "refresh_token")
            {
                return Json(new dto.ResponseData
                {
                    Code = "901",
                    Message = "null of parameters",
                    Data = null
                });
            }
            //}

            //else if (parameters.ClientId != _settings.Value.AppClient.ClientId || parameters.ClientSecret != _settings.Value.AppClient.ClientSecret)
            //{

            //    return Json (new dto.ResponseData
            //    {
            //        Code = "800",
            //        Message = "invalid ClientId or ClientSecret",
            //        Data = null
            //    });

            //    //validate AntiForgeryToken
            //    //await _antiforgery.ValidateRequestAsync(HttpContext);
            //}

            if (parameters.GrantType == "password")
            {
                return Json(await DoPassword(parameters));
            }
            else if (parameters.GrantType == "refresh_token")
            {
                return Json(await DoRefreshToken(parameters));
            }
            else
            {
                return Json(new dto.ResponseData
                {
                    Code = "904",
                    Message = "bad request",
                    Data = null
                });
            }
        }
        //scenario 1 ： get the access-token by username and password
        private async Task<dto.ResponseData> DoPassword(LoginViewModel parameters)
        {
            if (parameters.ClientId != _settings.Value.AppClient.ClientId || parameters.ClientSecret != _settings.Value.AppClient.ClientSecret)
            {
                return new dto.ResponseData
                {
                    Code = "800",
                    Message = "invalid ClientId or ClientSecret",
                    Data = null
                };
            }

            if (CommonHelpers.IsValidEmail(parameters.Email)) //If email then get the user info
            {
                var userinfo = await _userManager.FindByEmailAsync(parameters.Email);
                parameters.UserName = userinfo != null ? userinfo.UserName : parameters.Email;

                //var userinfo = await _userManager.FindByEmailAsync(parameters.Email);
                //parameters.UserName = userinfo != null ? userinfo.UserName : parameters.Email;
                ////model.UserName = userinfo != null ? userinfo.UserName : model.Email;
            }
            else
            {
                //parameters.UserName = parameters.UserName;
                parameters.UserName = parameters.Email;
            }

            var result = await _signInManager.PasswordSignInAsync(parameters.UserName, parameters.Password, parameters.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return new dto.ResponseData
                {
                    Code = "801",
                    Message = "Invalid login and user info",
                    Data = null
                };
            }
            var userInfo = await _userManager.FindByNameAsync(parameters.UserName);
            if(userInfo!= null &&  System.DateTime.UtcNow > userInfo.ExpiryDateTime)
            {
                return new dto.ResponseData
                {
                    Code = "802",
                    Message = "The user validity has been expired ",
                    Data = null
                };
            }

            var lawyerId = GetCurrentUserLawyerId(userInfo);
            var refresh_token = Guid.NewGuid().ToString().Replace("-", "");
            var rToken = new dto.IdentityUserTokens
            {
                UserId = userInfo.Id,
                LoginProvider = "Local",
                Name = "RefreshToken",
                Value = refresh_token,
                IsStop = false
            };

            //store the refresh_token 
            if (await _identityUserTokensService.InsertUserTokensAsync(rToken))
            {
                return new dto.ResponseData
                {
                    Code = "802",
                    Message = "OK",
                    Data = GetJwt(userInfo.Id.ToString(), refresh_token, lawyerId, userInfo)
                    //Data = GetJwt(parameters.ClientId, refresh_token)
                };
            }
            else
            {
                return new dto.ResponseData
                {
                    Code = "803",
                    Message = "can not add token to database",
                    Data = null
                };
            }
        }

        //scenario 2 ： get the access_token by refresh_token
        private async Task<dto.ResponseData> DoRefreshToken(LoginViewModel parameters)
        {
            if (parameters.ClientId != _settings.Value.AppClient.ClientId || parameters.ClientSecret != _settings.Value.AppClient.ClientSecret)
            {
                return new dto.ResponseData
                {
                    Code = "804",
                    Message = "invalid ClientId or ClientSecret",
                    Data = null
                };
            }

            if (string.IsNullOrEmpty(parameters.RefreshToken))
            {
                return new dto.ResponseData
                {
                    Code = "805",
                    Message = "refresh token null",
                    Data = null
                };
            }
            var tokenCollection = await _identityUserTokensService.GetToken(parameters.RefreshToken);

            var token = tokenCollection.FirstOrDefault();
            if (token == null)
            {
                return new dto.ResponseData
                {
                    Code = "806",
                    Message = "can not refresh token",
                    Data = null
                };
            }

            if (token.IsStop)
            {
                return new dto.ResponseData
                {
                    Code = "807",
                    Message = "refresh token has expired",
                    Data = null
                };
            }

            var refresh_token = Guid.NewGuid().ToString().Replace("-", "");
            token.IsStop = false;
            token.Value = refresh_token;
            //expire the old refresh_token and add a new refresh_token
            var updateFlag = await _identityUserTokensService.UpdateUserTokensAsync(token);

            var userInfo = await _userManager.FindByIdAsync(token.UserId.ToString());
            var lawyerId = GetCurrentUserLawyerId(userInfo);

            //var addFlag = await _identityUserTokensService.InsertUserTokensAsync(new dto.IdentityUserTokens
            //{
            //    UserId = 1,
            //    LoginProvider = "",
            //    Name = "",
            //    Value = "",
            //    IsStop = false             
            //});

            if (userInfo != null && System.DateTime.UtcNow > userInfo.ExpiryDateTime)
            {
                return new dto.ResponseData
                {
                    Code = "802",
                    Message = "The user validity has been expired ",
                    Data = null
                };
            }

            if (updateFlag.HasValue)
            {
                return new dto.ResponseData
                {
                    Code = "808",
                    Message = "OK",
                    Data = GetJwt(token.UserId.ToString(), refresh_token, lawyerId, userInfo)
                };
            }
            else
            {
                return new dto.ResponseData
                {
                    Code = "809",
                    Message = "can not expire token or a new token",
                    Data = null
                };
            }
        }

        private dto.UserToken GetJwt(string client_id, string refresh_token, int lawyerId, CauselistsIdentityUser causelistsIdentityUser)
        {
            var requestAt = DateTime.UtcNow;
            var claims = new Claim[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, client_id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, requestAt.ToUniversalTime().ToString(), ClaimValueTypes.Integer64),
                new Claim("lawyerId", lawyerId.ToString()),
                new Claim("ExpiryDateTime" , causelistsIdentityUser.ExpiryDateTime.ToString("yyyy-MM-dd")),
        };



            var symmetricKeyAsBase64 = _settings.Value.JWTSettings.Secret;
            var keyByteArray = Encoding.ASCII.GetBytes(symmetricKeyAsBase64);
            var signingKey = new SymmetricSecurityKey(keyByteArray);
            var jwt = new JwtSecurityToken(
                issuer: _settings.Value.JWTSettings.Issuer,
                audience: _settings.Value.JWTSettings.Audience,
                claims: claims,
                notBefore: requestAt,
                expires: requestAt.Add(_settings.Value.JWTSettings.ExpiresSpan),
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);
            var response = new dto.UserToken
            {
                access_token = encodedJwt,
                expires_in = (int)_settings.Value.JWTSettings.ExpiresSpan.TotalSeconds,
                tokey_type = _settings.Value.JWTSettings.TokenType,
                refresh_token = refresh_token,
            };
            return response;
        }
        #endregion      
        //var retVal = JsonConvert.SerializeObject(response, new JsonSerializerSettings { Formatting = Formatting.None, StringEscapeHandling = StringEscapeHandling.EscapeNonAscii });
        //retVal = retVal.Replace("\\", "");
        //return JsonConvert.SerializeObject(response, new JsonSerializerSettings { Formatting = Formatting.None, StringEscapeHandling= StringEscapeHandling.EscapeNonAscii  });
        /*end tokens */

        private int GetCurrentUserLawyerId(CauselistsIdentityUser user)
        {
            int lawyerId = 0;
            if (user != null)
            {
                if (IsCurrentUserClerk(user))
                {
                    var clerk =  _clerckService.GetClerckByIdentityUserId(user.Id).Result;
                    if (clerk != null && clerk.LawyerId.HasValue)
                    {
                        lawyerId = clerk.LawyerId.Value;
                    }
                }
                else //lawyers 
                {
                    lawyerId = user.Id;
                }
            }
            return lawyerId;
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        private void AddErrors(string key, string errorMessage)
        {
            ModelState.AddModelError(key, errorMessage);
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }

        //TO entity method for lawyer and clients 
        private dto.Lawyer ToLawyerEntity(RegisterViewModel model, int id)
        {
            return new dto.Lawyer
            {
                LawyerName = model.Name,
                IdentityUserId = id,
                LawyerId = id,
                LawyerEmail = new dto.Email { EmailValue = model.Email },
                LawyerPhone = new dto.Phone { PhoneNumber = model.MobilePhoneNumber, PhoneTypeId = (int)Common.PhoneTypes.Mobile }
            };
        }

        //To Entity method for clients
        private dto.Client ToClientEntity(RegisterViewModel model, int id)
        {
            return new dto.Client
            {
                ClientName = model.Name,
                ClientTypeId = (int)Common.ClientsType.CorporateClient,
                ClientEmail = new dto.Email { EmailValue = model.Email },
                ClientPhone = new dto.Phone { PhoneNumber = model.MobilePhoneNumber, PhoneTypeId = (int)Common.PhoneTypes.Mobile },
                IdentityUserId = id
            };
        }
        private dto.NewsLetterSubscription ToNewsLetterSubscriptionEntity(RegisterViewModel model)
        {
            return new dto.NewsLetterSubscription
            {
                NewsLetterSubscriptionGuid = System.Guid.NewGuid(),
                NewsLetterSubscriptionEmail = model.Email,
                NewsLetterSubscriptionActive = true,
                NewsLetterSubscriptionCreatedOnUtc = System.DateTime.UtcNow
            };
        }
        #endregion
    }
}

/*
http://www.c-sharpcorner.com/article/handle-refresh-token-using-asp-net-core-2-0-and-json-web-token/ 
*/

//if(model.UserChannel == UserChannel.WebSite)
//{

//    return new JsonResult("Ok");
//}

/* 
 return new JsonResult(  new Dictionary<string, object>
  {
    { "access_token", GetAccessToken(Credentials.Email) },
    { "id_token", GetIdToken(user) }
  });

 */
//if (result.RequiresTwoFactor)
//{
//    return RedirectToAction(nameof(SendCode), new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
//}
//if (result.IsLockedOut)
//{
//    _logger.LogWarning(2, "User account locked out.");
//    return View("Lockout");
//}
//validate the client_id/client_secret/username/password                                          
//var isValidated = UserInfo.GetAllUsers().Any(x => x.ClientId == parameters.client_id
//                        && x.ClientSecret == parameters.client_secret
//                        && x.UserName == parameters.username
//                        && x.Password == parameters.password);

//Create lawyer
//or create clients
//Check duplicate email 
//Check duplicate phone 
//validate security code 
//If only email then user name and email will be same
//if phone then username will be phone
//Set identity user properties and roles 
//Creaate users 
//get the id of the user 
//Create default orginizations for lawyers 
//Create phone
//Create email 
//Set city, province and country of the lawyers 
//If user is lawyer then create lawyer
//If user is corporate clients then create corporate clients

// POST: /Account/Login
//        [HttpPost]
//        [AllowAnonymous]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
//        {
//            if(_device.Type == DeviceType.Mobile)
//            {
//                //validate ClientId and ClientSecret
//            }
//            else
//            {
//                //validate AntiForgeryToken
//                await _antiforgery.ValidateRequestAsync(HttpContext);
//            }
//            //HttpContext.Request.Cookies
//            ViewData["ReturnUrl"] = returnUrl;
//            //if (Request.Host.Value.Url.Host !== Request.Scheme..UrlReferrer.Host)
//            //{
//                //request come from different domain
////}
//            if (ModelState.IsValid)
//            {
//                if (CommonHelpers.IsValidEmail(model.Email)) //If email then get the user info
//                {
//                    var userinfo = await _userManager.FindByEmailAsync(model.Email);
//                    model.UserName = userinfo != null ? userinfo.UserName : model.Email;
//                }
//                else
//                {
//                    model.UserName = model.Email;
//                }
//                /*User will login with email or password. check if model has valid email then search user with email and login with user name
//                 * if not valid email then login with userName. The user name will be email or phone?      
//                 */
//                // This doesn't count login failures towards account lockout
//                // To enable password failures to trigger account lockout, set lockoutOnFailure: true
//                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
//                if (result.Succeeded)
//                {
//                    //_logger.LogInformation(1, "User logged in.");
//                    return RedirectToLocal(returnUrl);
//                }
//                else
//                {
//                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
//                    return View(model);
//                }
//            }
//            // If we got this far, something failed, redisplay form
//            return View(model);
//        }

//https://nozzlegear.com/blog/send-and-validate-an-asp-net-antiforgerytoken-as-a-request-header
// POST: /Account/LogOff
//[HttpPost]
//[ValidateAntiForgeryToken]
//public async Task<IActionResult> LogOff()
//{
//    await _signInManager.SignOutAsync();
//    _logger.LogInformation(4, "User logged out.");
//    return RedirectToAction(nameof(HomeController.Index), "Home");
//}