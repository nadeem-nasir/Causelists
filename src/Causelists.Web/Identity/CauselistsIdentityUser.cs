using Identity.Dapper.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Causelists.Web.Identity
{
    public class CauselistsIdentityUser : DapperIdentityUser
    {
       
        public CauselistsIdentityUser() { }
        public CauselistsIdentityUser(string userName) : base(userName) { }
        public DateTime? IsDeletedDateTime { get; set; }
        public DateTime ExpiryDateTime { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string UserChannel { get; set; }
    }
}
