using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CaseType")]
    public partial class CaseType :BaseDTO
    {
        public CaseType()
        {
            TypeOfCase = new HashSet<TypeOfCase>();
        }

       [Key]
        public int CaseTypeId { get; set; }
        public string CaseTypeName { get; set; }

        public virtual ICollection<TypeOfCase> TypeOfCase { get; set; }
    }
}
