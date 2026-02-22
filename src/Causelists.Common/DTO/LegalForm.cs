using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("LegalForm")]
    public partial class LegalForm : BaseDTO
    {
        [Key]
        public int LegalFormId { get; set; }
        public Guid LegalFormDownloadGuid { get; set; }
        public bool LegalFormUseDownloadUrl { get; set; }
        public string LegalFormDownloadUrl { get; set; }
        public byte[] LegalFormDownloadBinary { get; set; }
        public string LegalFormContentType { get; set; }
        public string LegalFormFilename { get; set; }
        public string LegalFormExtension { get; set; }
        public bool LegalFormIsNew { get; set; }

        public string LegalFormsDescription { get; set; }

        public string LegalFormsName { get; set; }
    }

    [Table("LegalForm")]
    public class legalFormShort
    {
        [Key]
        public int LegalFormId { get; set; }
        public Guid LegalFormDownloadGuid { get; set; }      
        public string LegalFormContentType { get; set; }
        public string LegalFormFilename { get; set; }
        public string LegalFormExtension { get; set; }
        public string LegalFormsDescription { get; set; }
        public string LegalFormsName { get; set; }

    }
}
