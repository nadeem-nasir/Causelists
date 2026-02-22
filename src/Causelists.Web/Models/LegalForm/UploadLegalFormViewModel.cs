using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace Causelists.Web.Models.LegalForm
{
    public class UploadLegalFormViewModel
    {
        [Required]
        public string LegalFormFile { get; set; }
        [Required]
        public string LegalFormName { get; set; }
        [Required]
        public string LegalFormDescription { get; set; }
    }
}
