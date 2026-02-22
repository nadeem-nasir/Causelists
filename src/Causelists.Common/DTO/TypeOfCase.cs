using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("TypeOfCase")]
    public partial class TypeOfCase :BaseDTO
    {
        [Key]
        public int CaseId { get; set; }
        public int CaseTypeId { get; set; }

        public virtual Case Case { get; set; }
        public virtual CaseType CaseType { get; set; }
    }
}
