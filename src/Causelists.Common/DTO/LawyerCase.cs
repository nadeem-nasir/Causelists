using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("LawyerCase")]
    public partial class LawyerCase :BaseDTO
    {
        [Key]
        public int LawyerCaseId { get; set; }
        public int LawyerId { get; set; }
        public int CaseId { get; set; }
        public int? ClerckId { get; set; }

        public virtual Case Case { get; set; }
        public virtual Clerck Clerck { get; set; }
        public virtual Lawyer Lawyer { get; set; }
    }
}
