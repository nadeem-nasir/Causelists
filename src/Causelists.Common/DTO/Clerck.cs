using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Clerck")]
    public partial class Clerck :BaseDTO
    {
        public Clerck()
        {
            LawyerCase = new HashSet<LawyerCase>();
        }

        [Key]
        public int ClerckId { get; set; }
        [Required]
        public string ClerckName { get; set; }
        public int? ClerckEmailId { get; set; }
        public int? ClerckPhoneId { get; set; }
        public int? LawyerId { get; set; }
        public virtual ICollection<LawyerCase> LawyerCase { get; set; }
        public virtual Email ClerckEmail { get; set; }
        [Required]
        public virtual Phone ClerckPhone { get; set; }
        public int? IdentityUserId { get; set; }

        /* only for user*/
        [Editable(false)]
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Editable(false)]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Editable(false)]
        [Display(Name = "User Channel")]
        public UserChannel UserChannel { get; set; } = UserChannel.WebSite;

    }

    /* change password, seprate method*/

    [Table("Clerck")]
    public partial class ClerckResetPassword : BaseDTO
    {
        [Required]
        public int ClerckId { get; set; }
        [Editable(false)]
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Editable(false)]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }
    }
    /*update clerck profile or info */

    [Table("Clerck")]
    public partial class ClerckResetInfo : BaseDTO
    {
        [Required]
        public int ClerckId { get; set; }
        public string ClerckName { get; set; }
        public int? ClerckEmailId { get; set; }
        public int? ClerckPhoneId { get; set; }
        public virtual Email ClerckEmail { get; set; }
        [Required]
        public virtual Phone ClerckPhone { get; set; }
        [Editable(false)]
        public int? IdentityUserId { get; set; }

    }
}
