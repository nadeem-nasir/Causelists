using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("SecurityCode")]
    public class SecurityCode:BaseDTO
    {
        [Key]
        public int SecurityCodeId { get; set; }
        public string SecurityCodeValue { get; set; }
        public int? CodeStatusId { get; set; }
        public DateTime? CreationDateTime { get; set; }
        public DateTime? UsedDateTime { get; set; }
        public int? UsedUserId { get; set; }
        public string SecurityCodeType { get; set; }
    }

    public class SecurityCodeGeneration
    {
       public int TotalCodeToGenerate { get; set; }
        public int SecurityCodeTypeId { get; set; } = 12;
    }

}
