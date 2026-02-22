using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Court")]
    public partial class Court :BaseDTO
    {
        public Court()
        {
            LawyerCourt = new HashSet<LawyerCourt>();
        }
        [Key]

        public int CourtId { get; set; }
        [Required]
        public string CourtName { get; set; }
        public int? CourtCityId { get; set; }
        [Editable(false)]
        public int LawyerId { get; set; }
        public virtual ICollection<LawyerCourt> LawyerCourt { get; set; }
        public virtual City CourtCity { get; set; }
        [Editable(false)]
        public virtual string CourtCityName { get; set; }
        /// <summary>
        /// only for pagging
        /// </summary>
        [Editable(false)]
        public int TotalCount { get; set; }
    }
}
