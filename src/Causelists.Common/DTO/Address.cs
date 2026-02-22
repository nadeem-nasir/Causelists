using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Address")]
    public partial class Address: BaseDTO
    {
        public Address()
        {
            Client = new HashSet<Client>();
            Lawyer = new HashSet<Lawyer>();
            Organization = new HashSet<Organization>();
        }

        [Key]
        public int AddressId { get; set; }
        public string AddressCompleteDetail { get; set; }
        public int? AddressCityId { get; set; }
        public string AddressSpecialInfo { get; set; }

        public virtual ICollection<Client> Client { get; set; }
        public virtual ICollection<Lawyer> Lawyer { get; set; }
        public virtual ICollection<Organization> Organization { get; set; }
    }
}
