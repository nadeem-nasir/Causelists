using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CasePayment")]
    public partial class CasePayment :BaseDTO
    {
        [Key]
        public int CasePaymentId { get; set; }
        public int CaseId { get; set; }
        public decimal? CasePaidAmount { get; set; }
        public DateTime? CasePaidDate { get; set; }

        public virtual Case Case { get; set; }
    }
}
