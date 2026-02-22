using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Organization")]
    public partial class Organization :BaseDTO
    {
        public Organization()
        {
            //OrganizationLawyer = new HashSet<OrganizationLawyer>();
        }

        [Key]
        public int OrganizationId { get; set; }
        public string OrganizationName { get; set; }
        public int OrganizationSortId { get; set; }
        //public int? OrganizationAddressId { get; set; }
        //public virtual ICollection<OrganizationLawyer> OrganizationLawyer { get; set; }
        //public virtual Address OrganizationAddress { get; set; }
    }
}
