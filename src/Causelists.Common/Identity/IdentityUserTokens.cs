using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Causelists.Common.DTO
{
    [Table("IdentityUserTokens")]
    public class IdentityUserTokens:BaseDTO
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string LoginProvider { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsStop { get; set; }
    }
}
