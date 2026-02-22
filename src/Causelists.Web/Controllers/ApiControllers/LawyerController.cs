using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using System.Net.Http.Headers;
using System.Linq;
using System.IO;
using Microsoft.AspNetCore.Authorization;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/lawyers")]
    [Authorize]
    public class LawyerController : BaseApiController
    {
        public readonly ILawyerService lawyerService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IClerckService _clerckService;
        public LawyerController(ILawyerService lawyerService, IClerckService clerckService,  UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            this.lawyerService = lawyerService;
            this._userManager = userManager;
            this._clerckService = clerckService;
        }

        #region  lawyers

        /// <summary>
        /// get all lawyers 
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet("{filters}", Name = "GetAllLawyer")]
        public async Task<IEnumerable<dto.Lawyer>> Get(string filters)
        {
            return await this.lawyerService.GetLawyerAllAsync();
        }

        /// <summary>
        /// get lawyer with user id id 
        /// </summary>
        /// <returns></returns>
        [HttpGet(Name = "GetLawyer")]
        public async Task<IActionResult> GetByUserId()
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }

            var lawyerProfile = new dto.LawyerProfile();
            int lawyerId = 0;
            int clerkId = 0;
            if (IsCurrentUserClerk(user))
            {
                var clerk = await _clerckService.GetClerckByIdentityUserId(user.Id);
                if (clerk != null && clerk.LawyerId.HasValue)
                {
                    lawyerId = clerk.LawyerId.Value;
                    clerkId = clerk.ClerckId;
                }

            }
            else //lawyers 
            {
                lawyerId = user.Id;
                clerkId = 0;
            }
            if (clerkId <= 0)
            {
                lawyerProfile = await this.lawyerService.GetLawyerProfileAsync(lawyerId);
                lawyerProfile.isClerck = false;
            }
            else
            {
                var clerk = await _clerckService.GetByIdAsync(clerkId);
                lawyerProfile.IdentityUserId = clerk.IdentityUserId;
                lawyerProfile.LawyerName = clerk.ClerckName;
                lawyerProfile.LawyerEmail = clerk.ClerckEmail?.EmailValue;
                lawyerProfile.LawyerPhone = clerk.ClerckPhone?.PhoneNumber;
                lawyerProfile.isClerck = true;
            }
            if (lawyerProfile == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
           
            if (lawyerProfile == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(lawyerProfile);
        }


        /// <summary>
        /// get lawyer with lawyer id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetLawyers")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this.lawyerService.GetLawyerByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// create new lawyer 
        /// </summary>
        /// <param name="lawyer"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.Lawyer lawyer)
        {
            try
            {
                if (lawyer == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var result = await this.lawyerService.InsertLawyerAsync(lawyer);
                if (result.HasValue && result.Value > 0)
                {
                    lawyer.LawyerId = result.Value;
                    return CreatedAtRoute("GetLawyers", new { id = lawyer.LawyerId }, lawyer);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// delete a lawyer 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>

        [HttpDelete("{id}", Name = "DeleteLawyers")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this.lawyerService.DeleteLawyerAsync(id);
                if (result.Status == dto.RepositoryActionStatus.Deleted)
                {
                    return StatusCode(StatusCodes.Status204NoContent);
                }
                else if (result.Status == dto.RepositoryActionStatus.NotFound)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// update lawyer, full update 
        /// </summary>
        /// <param name="lawyerProfile"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.LawyerProfile lawyerProfile)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (lawyerProfile== null || user== null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                int lawyerId = GetCurrentUserLawyerId();
                
                if((!lawyerProfile.IdentityUserId.HasValue) || (lawyerProfile?.IdentityUserId <= 0))
                {
                    lawyerProfile.IdentityUserId = lawyerId;
                }


                string newEmail = "";
                string newPhone = "";
                IdentityResult identityResult = null;
                var result =  await this.lawyerService.UpdateLawyerProfileAsync(lawyerProfile);              
                //Todo: pre selected city and update username, email in identity table?
                if(result.Status == dto.RepositoryActionStatus.Updated)
                {
                    if(lawyerProfile.LawyerEmail!= null && lawyerProfile.LawyerEmail!= user.Email)
                    {
                        var isEmailAlready = await _userManager.FindByEmailAsync(lawyerProfile.LawyerEmail);
                        if(isEmailAlready== null)
                        {
                            newEmail = lawyerProfile.LawyerEmail;

                            user.Email = lawyerProfile.LawyerEmail;
                        }
                        //change email
                    }
                    if (lawyerProfile.LawyerPhone != null && lawyerProfile.LawyerPhone != user.UserName)
                    {
                        var isPhonelAlready = await _userManager.FindByNameAsync(lawyerProfile.LawyerPhone);

                        if(isPhonelAlready== null)
                        {
                            newPhone = lawyerProfile.LawyerPhone;
                            user.UserName = lawyerProfile.LawyerPhone;
                            user.PhoneNumber = lawyerProfile.LawyerPhone;
                        }
                        //change user name 
                    }
                    if((!string.IsNullOrEmpty(newEmail) )|| (! string.IsNullOrEmpty(newPhone)))
                    {
                        identityResult = await _userManager.UpdateAsync(user);
                        if(identityResult.Succeeded)
                        {
                            return StatusCode(StatusCodes.Status200OK);
                        }
                    }
                }
                if (result.Status == dto.RepositoryActionStatus.Updated && identityResult == null)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex )
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        #endregion

        #region profile picture upload
        /// <summary>
        /// upload lawyer profile picture 
        /// </summary>
        /// <param name="profilePictureFile"></param>
        /// <returns></returns>
        [HttpPost("{profilePictureFile}", Name = "UploadProfilePictureAsync")]
        public async Task<ActionResult> UploadProfilePictureAsync([FromForm]ICollection<IFormFile> profilePictureFile)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (!Request.HasFormContentType || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if (profilePictureFile.Count > 0)
                {
                    var profilePicture = profilePictureFile.FirstOrDefault();
                    var fileDB = new dto.Picture();
                    var fileName = ContentDispositionHeaderValue.Parse(profilePicture.ContentDisposition).FileName.Trim('"');
                    using (var memoryStream = new MemoryStream())
                    {
                        await profilePicture.CopyToAsync(memoryStream);
                        fileDB.PictureId = 0;
                        fileDB.PicturePictureBinary = memoryStream.ToArray();
                        fileDB.PictureMimeType = profilePicture.ContentType;
                        fileDB.PictureSeoFilename = string.Empty;
                        fileDB.PictureAltAttribute = string.Empty;
                        fileDB.PictureTitleAttribute = string.Empty;
                        fileDB.PictureIsNew = true;
                        fileDB.PictureFilename = fileName;
                        var retVal = await this.lawyerService.InsertOrUpdateLawyerProfilePictureAsync(fileDB, user.Id);
                        if(retVal<=  0)
                        {
                            return StatusCode(StatusCodes.Status500InternalServerError);
                        }
                    }
                    return StatusCode(StatusCodes.Status200OK);
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion
        #region Case
        #endregion
    }
}
