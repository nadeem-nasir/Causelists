using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Causelists.Common;
using Causelists.Web.Identity;
using Causelists.Common.Interfaces;
using Causelists.Service.Interfaces;
using Causelists.Models.AccountViewModels;
using dto = Causelists.Common.DTO;
using Causelists.Common.CommonHelpers;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Microsoft.Extensions.Options;
using Causelists.Common.AppSettings;
using Microsoft.AspNetCore.Http;

namespace Causelists.Web.Controllers.WebControllers
{
    public class BaseWebController: Controller
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public BaseWebController(UserManager<CauselistsIdentityUser> userManager)
        {
            this._userManager = userManager;
        }

        [NonAction]
        public Task<CauselistsIdentityUser> GetCurrentUserAsync()
        {
            return _userManager.GetUserAsync(HttpContext.User);
        }

        [NonAction]
        public int GetCurrentUserId()
        {
            int userId = 0;
            int.TryParse(_userManager.GetUserId(HttpContext.User), out userId);
            return userId;
        }

        [NonAction]
        public bool IsCurrentUserLawyer(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;
            return roles.Contains(UserRoles.Lawyers.ToString()) ? true : false;
        }

        [NonAction]
        public bool IsCurrentUserClerk(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;

            return roles.Contains(UserRoles.Clerks.ToString()) ? true : false;
        }

        [NonAction]
        public bool IsCurrentUserCorporateClient(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;

            return roles.Contains(UserRoles.CorporateClient.ToString()) ? true : false;
        }

        [NonAction]
        public bool IsCurrentUserLawyersOrClerk(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;
            return roles.Contains(UserRoles.Lawyers.ToString())|| roles.Contains(UserRoles.Clerks.ToString()) ? true : false;
        }

        [NonAction]
        public bool IsCurrentUserAdmin(CauselistsIdentityUser user)
        {
            var roles = this._userManager.GetRolesAsync(user).Result;
            return roles.Contains(UserRoles.Administrator.ToString()) ? true : false;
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
