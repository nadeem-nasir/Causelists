using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Country")]
    public partial class Country :BaseDTO
    {
        public Country()
        {
            Province = new HashSet<Province>();
        }
        [Key]
        public int CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryTwoLetterIsoCode { get; set; }
        public string CountryThreeLetterIsoCode { get; set; }
        public int CountryNumericIsoCode { get; set; }
        public bool CountrySubjectToVat { get; set; }
        public bool CountryPublished { get; set; }
        public int CountrySortOrder { get; set; }

        public virtual ICollection<Province> Province { get; set; }
    }
}
