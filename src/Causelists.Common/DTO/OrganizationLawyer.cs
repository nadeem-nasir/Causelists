using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("OrganizationLawyer")]
    public partial class OrganizationLawyer :BaseDTO
    {
        [Key]
        [Required]
        public int OrganizationId { get; set; }
        public int LawyerId { get; set; }

        public virtual Lawyer Lawyer { get; set; }
        public virtual Organization Organization { get; set; }
    }
}
