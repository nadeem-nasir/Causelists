using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("ClientDepartment")]
    public class ClientDepartment :BaseDTO
    {
        [Key]
        public int  ClientDepartmentId { get; set; }
        public int  ClientId { get; set; }
        public string DepartmentContactPerson { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentEmail { get; set; }
        public string DepartmentPhone { get; set; }
        public string DepartmentPhone2 { get; set; }
        public string DepartmentDescription { get; set; }
    }
}


//DepartmentPhone2