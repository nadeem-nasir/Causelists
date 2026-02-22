using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Causelists.Web.Identity
{
    public class CauselistsClaimsPrincipalFactory : UserClaimsPrincipalFactory<CauselistsIdentityUser, CauselistsIdentityRole>
    {
        public CauselistsClaimsPrincipalFactory(
            UserManager<CauselistsIdentityUser> userManager,
            RoleManager<CauselistsIdentityRole> roleManager,
            IOptions<IdentityOptions> optionsAccessor)
            : base(userManager, roleManager, optionsAccessor)
        {

        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(CauselistsIdentityUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            //identity.AddClaim(new Claim("ContactName", user.ExpiryDateTime ?? ""));
            return identity;
        }
    }
}


//https://korzh.com/blogs/net-tricks/aspnet-identity-store-user-data-in-claims