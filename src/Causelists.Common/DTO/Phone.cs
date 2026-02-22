using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Phone")]
    public partial class Phone :BaseDTO
    {
        public Phone()
        {
            //Clerck = new HashSet<Clerck>();
            //Client = new HashSet<Client>();
            //Lawyer = new HashSet<Lawyer>();
        }

        [Key]
        public int PhoneId { get; set; }
        public string PhoneNumber { get; set; }
        public int? PhoneTypeId { get; set; }

        //public virtual ICollection<Clerck> Clerck { get; set; }
        //public virtual ICollection<Client> Client { get; set; }
        //public virtual ICollection<Lawyer> Lawyer { get; set; }
        //public virtual PhoneType PhoneType { get; set; }
    }
}
