using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.Models.ManageViewModels
{
    public class ResetPasswordEmailViewModel
    {
        public string CallbackUrl { get; set; }
        public string FullName { get; set; }
    }
}
