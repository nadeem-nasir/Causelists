using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Routing;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Causelists.Common;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/Clerck")]
    [Authorize]
    public class ClerckController : BaseApiController
    {
        private readonly IClerckService _clerckService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;

        const int maxPageSize = 2;
        public ClerckController(IClerckService clerckService, UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            _clerckService = clerckService;
            this._userManager = userManager;
        }

        /// <summary>
        /// Get all clerck
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.Clerck>> Get()
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            

            return await this._clerckService.GetClerckAllByLawyerIdAsync(lawyerId);
        }
        /// <summary>
        /// get clerck by id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetClerck")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._clerckService.GetByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// get clerck page list
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="rowsPerPage"></param>
        /// <param name="conditions"></param>
        /// <param name="orderBy"></param>
        /// <param name="parameters"></param>
        /// <param name="fields"></param>
        /// <returns></returns>

        [HttpGet("{pageNumber}/{rowsPerPage}", Name = "GetClerckPageListAsync")]
        public async Task<IActionResult> GetClerckPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string conditions = null, string orderBy = "ClerckName ASC", object parameters = null, string fields = null)
        {
            try
            {
                List<string> lstOfFields = new List<string>();

                if (fields != null)
                {
                    lstOfFields = fields.ToLower().Split(',').ToList();
                }
                var result = await this._clerckService.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
                if (result == null)
                {
                    // 404 - expenseGroup doesn't exist
                    StatusCode(StatusCodes.Status404NotFound);
                }
                return new ObjectResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// create a new clerck
        /// </summary>
        /// <param name="clerck"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.Clerck clerck)
        {

            var user = await GetCurrentUserAsync();
            try
            {
                if (clerck == null || user == null || !ModelState.IsValid || !IsCurrentUserLawyer(user))
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                //set Limit, can add only 10 clercks
               var totalClerckList =  await _clerckService.GetClerckAllByLawyerIdAsync(user.Id);
                if(totalClerckList.Count() >= 20)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "you can add maximum of 20 associates/clercks");
                }

                var newUserRequest = new CauselistsIdentityUser();

                if (clerck.ClerckEmail != null && !string.IsNullOrEmpty(clerck.ClerckEmail.EmailValue))
                {
                    var isEmail = await _userManager.FindByEmailAsync(clerck.ClerckEmail.EmailValue);
                    if (isEmail != null)
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable);
                    }
                    newUserRequest.Email = clerck.ClerckEmail.EmailValue;
                }

                if (clerck.ClerckPhone != null && !string.IsNullOrEmpty(clerck.ClerckPhone.PhoneNumber))
                {
                    var isPhone = await _userManager.FindByNameAsync(clerck.ClerckPhone.PhoneNumber);
                    if (isPhone != null)
                    {
                        return StatusCode(StatusCodes.Status406NotAcceptable);
                    }
                    newUserRequest.UserName = clerck.ClerckPhone.PhoneNumber;
                    newUserRequest.PhoneNumber = clerck.ClerckPhone.PhoneNumber;
                }
                if (string.IsNullOrEmpty(newUserRequest.Email))
                {
                    newUserRequest.Email = clerck.ClerckPhone.PhoneNumber;
                }
                newUserRequest.ExpiryDateTime = user.ExpiryDateTime;
                newUserRequest.CreateDateTime = System.DateTime.UtcNow;
                newUserRequest.UserChannel = clerck.UserChannel.ToString();
                newUserRequest.IsDeletedDateTime = null;
                var userResult = await _userManager.CreateAsync(newUserRequest, clerck.Password);
                //create clerk in clerck table
                if (userResult.Succeeded)
                {
                    var currentUser = await _userManager.FindByNameAsync(newUserRequest.UserName);
                    clerck.LawyerId = user.Id;
                    clerck.IdentityUserId = currentUser.Id;
                    await _userManager.AddToRoleAsync(currentUser, UserRoles.Clerks.ToString());

                    var result = await this._clerckService.InsertClerckAsync(clerck);
                    //Create user in identity: Todo?
                    if (result.HasValue && result.Value > 0)
                    {
                        clerck.ClerckId = result.Value;
                        return CreatedAtRoute("GetClerck", new { id = clerck.ClerckId }, clerck);
                    }
                }
                else
                {
                    StatusCode(StatusCodes.Status401Unauthorized);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// full update the clerck
        /// </summary>
        /// <param name="clerck"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.ClerckResetInfo clerck)
        {
            try
            {
                if (clerck == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var toUpdateClerck = await this._clerckService.GetByIdAsync(clerck.ClerckId);
                if (toUpdateClerck == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                var result = await this._clerckService.UpdateClerckAsync(clerck);
                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    toUpdateClerck = await this._clerckService.GetByIdAsync(clerck.ClerckId);
                    CauselistsIdentityUser clerckAsIdentityUser = null;
                    IdentityResult identityResult = null;
                    if (toUpdateClerck != null && toUpdateClerck.IdentityUserId.HasValue && toUpdateClerck.IdentityUserId.Value > 0)
                    {
                        clerckAsIdentityUser = await _userManager.FindByIdAsync(toUpdateClerck.IdentityUserId.Value.ToString());
                    }
                    else if (toUpdateClerck.ClerckPhone != null && !string.IsNullOrEmpty(toUpdateClerck.ClerckPhone.PhoneNumber))
                    {
                        clerckAsIdentityUser = await _userManager.FindByNameAsync(toUpdateClerck.ClerckPhone.PhoneNumber);
                    }
                    else if (toUpdateClerck.ClerckEmail != null && !string.IsNullOrEmpty(toUpdateClerck.ClerckEmail.EmailValue))
                    {
                        clerckAsIdentityUser = await _userManager.FindByEmailAsync(toUpdateClerck.ClerckEmail.EmailValue);
                    }
                    if (clerckAsIdentityUser != null && clerck.ClerckPhone != null && !string.IsNullOrEmpty(clerck.ClerckPhone.PhoneNumber))
                    {
                        var isAlready = await _userManager.FindByNameAsync(toUpdateClerck.ClerckPhone.PhoneNumber);
                        if (isAlready == null)
                        {
                            clerckAsIdentityUser.PhoneNumber = toUpdateClerck.ClerckPhone.PhoneNumber;
                            clerckAsIdentityUser.UserName = toUpdateClerck.ClerckPhone.PhoneNumber;
                        }
                        if (toUpdateClerck.ClerckEmail != null && !string.IsNullOrEmpty(toUpdateClerck.ClerckEmail.EmailValue))
                        {
                            var isEmailAlready = await _userManager.FindByEmailAsync(toUpdateClerck.ClerckEmail.EmailValue);
                            if (isEmailAlready == null)
                            {
                                clerckAsIdentityUser.Email = toUpdateClerck.ClerckEmail.EmailValue;
                            }
                        }
                        identityResult = await _userManager.UpdateAsync(clerckAsIdentityUser);
                    }
                    if (identityResult != null && identityResult.Succeeded)
                    {
                        return StatusCode(StatusCodes.Status200OK);
                    }
                    return StatusCode(StatusCodes.Status500InternalServerError);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// change the clerck password 
        /// </summary>
        /// <param name="clerck"></param>
        /// <returns></returns>
        [HttpPut("Password", Name = "PutClerckPassword")]
        public async Task<IActionResult> PutClerckPassword([FromBody] dto.ClerckResetPassword clerck)
        {
            try
            {
                if (clerck == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                //find clerck
                var toUpdateClerck = await this._clerckService.GetByIdAsync(clerck.ClerckId);
                if (toUpdateClerck == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }

                CauselistsIdentityUser clerckAsIdentityUser = null;
                if (toUpdateClerck != null && toUpdateClerck.IdentityUserId.HasValue && toUpdateClerck.IdentityUserId.Value > 0)
                {
                    clerckAsIdentityUser = await _userManager.FindByIdAsync(toUpdateClerck.IdentityUserId.Value.ToString());
                }
                else if (toUpdateClerck.ClerckPhone != null && !string.IsNullOrEmpty(toUpdateClerck.ClerckPhone.PhoneNumber))
                {
                    clerckAsIdentityUser = await _userManager.FindByNameAsync(toUpdateClerck.ClerckPhone.PhoneNumber);
                }
                else if (toUpdateClerck.ClerckEmail != null && !string.IsNullOrEmpty(toUpdateClerck.ClerckEmail.EmailValue))
                {
                    clerckAsIdentityUser = await _userManager.FindByEmailAsync(toUpdateClerck.ClerckEmail.EmailValue);
                }


                IdentityResult identityResult = null;
                if (clerckAsIdentityUser != null)
                {
                    if (clerckAsIdentityUser.PasswordHash != null)
                    {
                        identityResult = await _userManager.RemovePasswordAsync(clerckAsIdentityUser);
                    }
                    identityResult = await _userManager.AddPasswordAsync(clerckAsIdentityUser, clerck.Password);
                }
                if (identityResult != null && identityResult.Succeeded)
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

        /// <summary>
        /// delete the clerck
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteClerck")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._clerckService.DeleteAsync(id);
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
    }
}
