using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("LawyerCourt")]
    public partial class LawyerCourt :BaseDTO
    {
        [Key]
        [Required]
        public int CourtId { get; set; }
        public int LawyerId { get; set; }

        public virtual Court Court { get; set; }
        public virtual Lawyer Lawyer { get; set; }
    }
}
