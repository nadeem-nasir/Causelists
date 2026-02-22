using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

using Causelists.Web.Models.LegalForm;
using dto = Causelists.Common.DTO;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Net.Http.Headers;
using Causelists.Service.Interfaces;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;
// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Causelists.Web.Controllers.WebControllers
{
    //[Authorize]
    public class LegalFormController : BaseWebController
    {
        private readonly ILegalFormService _legalFormService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;

        public LegalFormController(ILegalFormService legalFormService, UserManager<CauselistsIdentityUser> userManager):base(userManager)
        {
            _legalFormService =legalFormService;
            this._userManager = userManager;
        }

        [ResponseCache(Duration = 1800)]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 1800)]
        [AllowAnonymous]
        public async Task<ActionResult> Forms()
        {
             var model = await _legalFormService.GetAllLegalFormShortAsync();

            return View(model);
        }

        [ResponseCache(Duration = 1800)]
        [AllowAnonymous]
        [HttpGet]
        public async Task<FileResult> DownLoadFile(int legalFormId)
        {
            try
            {
                var file = await _legalFormService.GetLegalFormByIdAsync(legalFormId);
                return File(file.LegalFormDownloadBinary, file.LegalFormContentType, file.LegalFormFilename);
             }
            catch (Exception)
            {
                RedirectToLocal("LegalForm/Forms");
            }
            RedirectToLocal("LegalForm/Forms");
            return null;
        }
        [ResponseCache(Duration = 1800)]
        [HttpGet]
        public ActionResult UploadFormsAsync()
        {


            return View();
        }
        
        [HttpPost]
        public async Task<ActionResult> UploadFormsAsync(UploadLegalFormViewModel model , IFormFile LegalFormFile)
        {
            try
            {
                if(ModelState.IsValid && LegalFormFile.Length > 0)
                {
                    var fileDB = new dto.LegalForm();                   
                    var fileName = ContentDispositionHeaderValue.Parse(LegalFormFile.ContentDisposition).FileName.Trim('"');
                    using (var memoryStream = new MemoryStream())
                    {
                        await LegalFormFile.CopyToAsync(memoryStream);
                        fileDB.LegalFormContentType = LegalFormFile.ContentType;
                        fileDB.LegalFormFilename = fileName;
                        fileDB.LegalFormDownloadGuid = Guid.NewGuid();
                        fileDB.LegalFormUseDownloadUrl = true;
                        fileDB.LegalFormExtension = string.Empty;
                        fileDB.LegalFormIsNew = true;
                        fileDB.LegalFormDownloadBinary = memoryStream.ToArray();
                        fileDB.LegalFormsName = model.LegalFormName;
                        fileDB.LegalFormsDescription = model.LegalFormDescription;
                        var result = await _legalFormService.InsertLawyerAsync(fileDB);
                        if(result.HasValue && result.Value> 0)
                        {
                            return View("UploadFormsAsync");
                        }
                    }
                }
            }
            catch (Exception ex)
            {           
                ModelState.AddModelError("", "Unable to save changes.  " + ex.Message);
            }
            return View(model);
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
    }
}
