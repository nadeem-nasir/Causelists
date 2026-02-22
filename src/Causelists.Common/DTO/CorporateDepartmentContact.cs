using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Causelists.Common.DTO
{
    [Table("CorporateDepartmentContact")]
    public class CorporateDepartmentContact : BaseDTO
    {
        public CorporateDepartmentContact()
        {

        }
        [Key]
        public int CorporateDepartmentContactId { get; set; }
        public int CorporateDepartmentId { get; set; }
        public string CorporateDepartmentEmail { get; set; }
        public string CorporateDepartmentPhone { get; set; }
    }
}
