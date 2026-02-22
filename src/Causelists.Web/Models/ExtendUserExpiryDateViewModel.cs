using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.Models
{
    public class ExtendUserExpiryDateViewModel
    {
        
        [Required]
        public string EmailOrPhone { get; set; }
        [Required]
        public int NumberOfMonth { get; set; }
    }
}
