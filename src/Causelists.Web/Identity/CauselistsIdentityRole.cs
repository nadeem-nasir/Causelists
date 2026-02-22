using Identity.Dapper.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.Identity
{
    public class CauselistsIdentityRole : DapperIdentityRole
    {
        //public bool IsDummy { get; set; }
        public CauselistsIdentityRole() { }
        public CauselistsIdentityRole(string roleName) : base(roleName)
        {
            
        }
    }
}
