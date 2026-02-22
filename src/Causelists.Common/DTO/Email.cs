using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Email")]
    public partial class Email :BaseDTO
    {
        public Email()
        {
            //Clerck = new HashSet<Clerck>();
            //Client = new HashSet<Client>();
            //Lawyer = new HashSet<Lawyer>();
        }

        [Key]
        public int EmailId { get; set; }
        public string EmailValue { get; set; }

        //public virtual ICollection<Clerck> Clerck { get; set; }
        //public virtual ICollection<Client> Client { get; set; }
        //public virtual ICollection<Lawyer> Lawyer { get; set; }
    }
}
