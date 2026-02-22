using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CaseScheduleType")]
    public class CaseScheduleType : BaseDTO
    {
        [Key]
        public int CaseScheduleTypeId { get; set; }
        public string CaseScheduleTypeName { get; set; }
        public int CaseScheduleTypeValue { get; set; }
    }
}
