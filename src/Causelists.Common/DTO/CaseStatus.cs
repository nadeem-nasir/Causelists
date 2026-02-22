using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CaseStatus")]
    public partial class CaseStatus :BaseDTO
    {
        public CaseStatus()
        {
            Case = new HashSet<Case>();
        }

        [Key]
        public int CaseStatusId { get; set; }
        public string CaseStatusName { get; set; }

        public virtual ICollection<Case> Case { get; set; }
    }
}
