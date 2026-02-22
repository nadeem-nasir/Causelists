using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("City")]
    public partial class City :BaseDTO
    {
        public City()
        {
            Court = new HashSet<Court>();
            LawyerCity = new HashSet<LawyerCity>();
        }

        [Key]
        public int CityId { get; set; }
        [Required]
        public string CityName { get; set; }
        public int CitySortId { get; set; } = 1;

        public virtual ICollection<Court> Court { get; set; }
        public virtual ICollection<LawyerCity> LawyerCity { get; set; }
    }
}
