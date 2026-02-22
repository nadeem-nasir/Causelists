using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO 
{
    [Table("CaseHearingHistory")]
    public partial class CaseHearingHistory:BaseDTO
    {
        [Key]
        public int CaseHearingId { get; set; }
        public int CaseId { get; set; }
        public DateTime? CaseHearingDate { get; set; }
        public string CaseCourtName { get; set; }
        public string CaseProceeding { get; set; }
        public virtual Case Case { get; set; }
        [Editable(false)]
        public int TotalCount { get; set; }
    }
}
