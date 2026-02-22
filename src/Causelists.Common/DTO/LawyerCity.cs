using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("LawyerCity")]
    public partial class LawyerCity :BaseDTO
    {
        [Key]
        public int CityId { get; set; }
        public int LawyerId { get; set; }

        public virtual City City { get; set; }
        public virtual Lawyer Lawyer { get; set; }
    }
}
