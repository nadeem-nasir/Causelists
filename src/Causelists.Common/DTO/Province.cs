using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Province")]
    public partial class Province :BaseDTO
    {
        [Key]
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public int? CountryId { get; set; }
        public int ProvinceSortId { get; set; }
        public virtual Country Country { get; set; }
    }
}
