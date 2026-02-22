using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("LawyerClient")]
    public class LawyerClient:BaseDTO
    {
        
        [Key]
        [Required]
        public int LawyerId { get; set; }
        public int ClientId { get; set; }
    }
}
