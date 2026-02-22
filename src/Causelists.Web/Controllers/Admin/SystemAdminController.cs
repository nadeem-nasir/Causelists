using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;

using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
using Causelists.Web.Filters;
using Causelists.Web.Models;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/SystemAdmin")]
    //[Authorize(Roles = "Administrator")]
    public class SystemAdminController : BaseApiController
    {
        const int maxPageSize = 2;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IUserPurchaseHistoryService _userPurchaseHistoryService;
        private readonly IClerckService _clerckService;
        public SystemAdminController(UserManager<CauselistsIdentityUser> userManager,
            IUserPurchaseHistoryService userPurchaseHistoryService, IClerckService clerckService) : base(userManager)
        {
            this._userManager = userManager;
            this._userPurchaseHistoryService = userPurchaseHistoryService;
            this._clerckService = clerckService;
        }

        [HttpPut("userinfo")]
        public async Task<IActionResult> UserInfo([FromBody]ExtendUserExpiryDateViewModel model)
        {
            try
            {              
                if (model == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "model state is null");
                }
                if (model.NumberOfMonth <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "Number Of Month is null");
                }
                if (!ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest, ModelState.Values.SelectMany(x => x.Errors));
                }

                var user = await _userManager.FindByNameAsync(model.EmailOrPhone);
                if (user == null)
                {
                    user =  await _userManager.FindByEmailAsync(model.EmailOrPhone);
                }

                if (user == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound, "user is not found");
                }

                var SuperAdmin = await GetCurrentUserAsync(); ;
                if(SuperAdmin == null)
                {
                    return  StatusCode(StatusCodes.Status400BadRequest, "system admin not found ");
                }
                if(!IsCurrentUserAdmin(SuperAdmin))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "system admin not found ");
                }

                var previousPurchase = await _userPurchaseHistoryService.GetWhereAsync(@"
                                                                  SELECT TOP (1) *  FROM UserPurchaseHistory
                                                                  WHERE IdentityUserId = @IdentityUserId
                                                                  ORDER BY ModifiedDateTime DESC ",
                                                                  new { IdentityUserId = user.Id });

                if (previousPurchase != null && previousPurchase.Count() > 0 && previousPurchase.FirstOrDefault().ModifiedDateTime >= System.DateTime.UtcNow.AddMonths(-1))
                {
                    return StatusCode(StatusCodes.Status400BadRequest, "User already extended in less then 30 days:  " + user.ExpiryDateTime.ToString());
                }

                IdentityResult identityResult = null;

                /* extend date */
                if (IsCurrentUserClerk(user))
                {
                    var clerk = await _clerckService.GetClerckByIdentityUserId(user.Id);
                    if (clerk != null && clerk.LawyerId.HasValue)
                    {
                        var lawyer = await _userManager.FindByIdAsync(clerk.LawyerId.Value.ToString());
                        lawyer.ExpiryDateTime = lawyer.ExpiryDateTime.AddMonths(model.NumberOfMonth);
                        identityResult = await _userManager.UpdateAsync(lawyer);
                        var clercksToUpdate = await this._clerckService.GetClerckAllByLawyerIdAsync(clerk.LawyerId.Value);
                        if (clercksToUpdate != null && clercksToUpdate.Count() > 0)
                        {
                            foreach (var clerck in clercksToUpdate)
                            {
                                if (clerck.IdentityUserId.HasValue && clerck.IdentityUserId.Value > 0)
                                {
                                    var clerkToUpdate = await _userManager.FindByIdAsync(clerck.IdentityUserId.ToString());
                                    clerkToUpdate.ExpiryDateTime = clerkToUpdate.ExpiryDateTime.AddMonths(model.NumberOfMonth);
                                    identityResult = await _userManager.UpdateAsync(clerkToUpdate);
                                }
                            }
                        }
                    }
                }
                else if (IsCurrentUserLawyer(user))
                {
                    //get the user
                    user.ExpiryDateTime = user.ExpiryDateTime.AddMonths(model.NumberOfMonth);
                    identityResult = await _userManager.UpdateAsync(user);
                    var clercks = await this._clerckService.GetClerckAllByLawyerIdAsync(user.Id);
                    if (clercks != null && clercks.Count() > 0)
                    {
                        foreach (var clerck in clercks)
                        {
                            if (clerck.IdentityUserId.HasValue && clerck.IdentityUserId.Value > 0)
                            {
                                var clerkToUpdate = await _userManager.FindByIdAsync(clerck.IdentityUserId.ToString());
                                clerkToUpdate.ExpiryDateTime = clerkToUpdate.ExpiryDateTime.AddMonths(model.NumberOfMonth);
                                identityResult = await _userManager.UpdateAsync(clerkToUpdate);
                            }
                        }
                    }
                    //get the clercks and update the clerck
                }
                else if (IsCurrentUserCorporateClient(user))
                {
                    //get the user and update 
                    user.ExpiryDateTime = user.ExpiryDateTime.AddMonths(model.NumberOfMonth);
                    identityResult = await _userManager.UpdateAsync(user);
                }
                if (identityResult != null && identityResult.Succeeded)
                {
                    await _userPurchaseHistoryService.InsertUserPurchaseHistoryAsync(new dto.UserPurchaseHistory
                    {
                        IdentityUserId = user.Id,
                        ModifiedSuperAdminId = SuperAdmin.Id,
                        ExtensionPeriodInMonth = model.NumberOfMonth,
                        ModifiedDateTime = System.DateTime.UtcNow
                    });
                    return StatusCode(StatusCodes.Status200OK);
                }
                /*end extend date  */
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}