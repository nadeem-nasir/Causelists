using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
using Causelists.Common;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/User")]
    public class UserController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IUserDeviceService _userDeviceService;
        private readonly IClerckService _clerckService;
        public UserController(UserManager<CauselistsIdentityUser> userManager,
            IUserDeviceService userDeviceService,
            IClerckService clerckService ) : base(userManager)
        {
            this._userManager = userManager;
            this._userDeviceService= userDeviceService;
            this._clerckService = clerckService;
        }

        [HttpGet("{id}", Name = "GetUserDevice")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._userDeviceService.GetByIdAsync(id);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        [HttpGet(Name = "GetUserDeviceByUserId")]
        public async Task<IActionResult> GetByUserId()
        {
            var user = await GetCurrentUserAsync();
            var item = await this._userDeviceService.GetByIdentityUserIdAsync(user.Id);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.UserDevice userDevice)
        {
            try
            {
                if (userDevice == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var user = await GetCurrentUserAsync();
                int lawyerId = 0;
                if (user == null || string.IsNullOrEmpty(userDevice.UserDeviceRegistrationId))
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                if (IsCurrentUserClerk(user))
                {
                    var clerk = await _clerckService.GetClerckByIdentityUserId(user.Id);
                    if (clerk != null && clerk.LawyerId.HasValue)
                    {
                        lawyerId = clerk.LawyerId.Value;
                        userDevice.IdentityUserId = clerk.IdentityUserId.Value; ;
                        userDevice.UserTypesId = (int)UserTypes.Clerks;
                    }
                }
                else //lawyers 
                {
                    lawyerId = user.Id;
                    userDevice.IdentityUserId = user.Id;
                }
                var isAlreadyRegister = await this._userDeviceService.GetByIdentityUserIdAsync(userDevice.IdentityUserId.Value);
                    //await this._userDeviceService.GetByUserDeviceRegistrationId(userDevice.UserDeviceRegistrationId);
                int? result = null;
                if (isAlreadyRegister == null || isAlreadyRegister.Count()<= 0)
                {                 
                    userDevice.UserTypesId = (int)UserTypes.Lawyers;
                    userDevice.UserId = user.Id;
                    userDevice.UserDeviceRegistrationDate = System.DateTime.Now;
                    userDevice.UserPhoneNumber = user.PhoneNumber;
                    result = await this._userDeviceService.InsertUserDeviceAsync(userDevice);
                }
                else //update 
                {
                    userDevice.UserDeviceIdLocal = isAlreadyRegister.FirstOrDefault().UserDeviceIdLocal;
                    userDevice.UserTypesId = (int)UserTypes.Lawyers;
                    userDevice.UserId = isAlreadyRegister.FirstOrDefault().UserId;
                    userDevice.UserDeviceRegistrationDate = System.DateTime.Now;
                    userDevice.UserPhoneNumber = user.PhoneNumber;
                    var updateResult = await this._userDeviceService.UpdateUserDeviceAsync(userDevice);
                    if (updateResult.Status == dto.RepositoryActionStatus.Updated)
                    {
                        userDevice.UserDeviceIdLocal = isAlreadyRegister.FirstOrDefault().UserDeviceIdLocal;
                        return CreatedAtRoute("GetUserDevice", new { id = userDevice.UserDeviceIdLocal }, userDevice);
                    }
                }
                if (result.HasValue && result.Value > 0)
                {
                    userDevice.UserDeviceIdLocal = result.Value;
                    return CreatedAtRoute("GetUserDevice", new { id = userDevice.UserDeviceIdLocal }, userDevice);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.UserDevice userDevice)
        {
            try
            {
                if (userDevice == null )
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result =  await this._userDeviceService.UpdateUserDeviceAsync(userDevice);

                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}