using Causelists.Common;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.Controllers.ApiControllers
{
    public class BaseApiController: Controller
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public BaseApiController(UserManager<CauselistsIdentityUser> userManager)
        {
            this._userManager = userManager;
        }

        /// <summary>
        /// Get current user
        /// </summary>
        /// <returns></returns>
        [NonAction]
        public Task<CauselistsIdentityUser> GetCurrentUserAsync()
        {
            return _userManager.GetUserAsync(HttpContext.User);
        }

        /// <summary>
        /// Get  user
        /// </summary>
        /// <returns></returns>
        [NonAction]
        public Task<CauselistsIdentityUser> GetCurrentByIdAsync(int userId)
        {
            return _userManager.FindByIdAsync(userId.ToString());
        }

        /// <summary>
        /// Get current user Id
        /// </summary>
        /// <returns></returns>
        [NonAction]
        public int GetCurrentUserId()
        {
            int userId = 0;
            int.TryParse(_userManager.GetUserId(HttpContext.User), out userId);
            return userId;
        }

        /// <summary>
        /// return true if current user is lawyer
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [NonAction]
        public bool IsCurrentUserLawyer(CauselistsIdentityUser user)
        {          
            var roles = this._userManager.GetRolesAsync(user).Result;       
            return roles.Contains(UserRoles.Lawyers.ToString()) ? true : false;
        }

        [NonAction]
        public bool IsCurrentUserAdmin(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;
            return roles.Contains(UserRoles.Administrator.ToString()) ? true : false;
        }

        /// <summary>
        /// return true if current user is clerck
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [NonAction]
        public bool IsCurrentUserClerk(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;

            return roles.Contains(UserRoles.Clerks.ToString()) ? true : false;
        }

        /// <summary>
        /// return true if current  user is client
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>

        [NonAction]
        public bool IsCurrentUserCorporateClient(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;

            return roles.Contains(UserRoles.CorporateClient.ToString()) ? true : false;
        }

        /// <summary>
        /// if current user is lawyer or clerck
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        [NonAction]
        public bool IsCurrentUserLawyersOrClerk(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;
            return roles.Contains(UserRoles.Lawyers.ToString()) || roles.Contains(UserRoles.Clerks.ToString()) ? true : false;
        }

        [NonAction]
        public int GetCurrentUserLawyerId()
        {
            int userId = 0;
            if (HttpContext.User.HasClaim(c => c.Type == "lawyerId"))
            {
                var val = HttpContext.User.Claims.Where(c => c.Type == "lawyerId").FirstOrDefault().Value;
                int.TryParse(val, out userId);
            }
            return userId;
        }
    }
}



