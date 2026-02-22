using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("PhoneType")]
    public partial class PhoneType :BaseDTO
    {
        public PhoneType()
        {
            Phone = new HashSet<Phone>();
        }

        [Key]
        public int PhoneTypeId { get; set; }
        public string PhoneTypeName { get; set; }

        public virtual ICollection<Phone> Phone { get; set; }
    }
}
