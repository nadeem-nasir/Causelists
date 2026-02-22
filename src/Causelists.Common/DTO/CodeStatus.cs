using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CodeStatus")]
    public  class CodeStatus : BaseDTO
    {
        [Key]
        public int CodeStatusId { get; set; }
        public string CodeStatusDescriptions { get; set; }
    }
}
