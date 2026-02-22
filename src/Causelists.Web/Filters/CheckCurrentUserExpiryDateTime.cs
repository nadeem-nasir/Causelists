using Causelists.Web.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.Filters
{
    public class CheckCurrentUserExpiryDateTime : ActionFilterAttribute
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public CheckCurrentUserExpiryDateTime(UserManager<CauselistsIdentityUser> userManager)
        {
            this._userManager = userManager;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var currentUser =   _userManager.GetUserAsync(context.HttpContext.User).Result;
            if(currentUser!=null && System.DateTime.UtcNow > currentUser.ExpiryDateTime )
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status402PaymentRequired;
                context.Result = new ContentResult()
                {
                    Content = "The user validity has been expired "
                };
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}
