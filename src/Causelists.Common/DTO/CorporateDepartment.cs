using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CorporateDepartment")]
    public class CorporateDepartment : BaseDTO
    {
        public CorporateDepartment()
        {
            CorporateDepartmentContact = new HashSet<CorporateDepartmentContact>();
        }
        [Key]
        public int CorporateDepartmentId { get; set; }
        public int CorporateClientId { get; set; }
        public string CorporateDepartmentName { get; set; }
        public string CorporateDepartmentDescription { get; set; }
        public string  CorporateDepartmentContactPerson { get; set; }

        [Editable(false)]
        public virtual ICollection<CorporateDepartmentContact> CorporateDepartmentContact { get; set; }

        [Editable(false)]
        public Client CorporateClient { get; set; }
    }
}
