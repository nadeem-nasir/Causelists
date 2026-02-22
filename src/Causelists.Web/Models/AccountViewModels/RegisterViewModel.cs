using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Causelists.Common;
using Microsoft.AspNetCore.Mvc;

namespace Causelists.Models.AccountViewModels
{
    public class RegisterViewModel
    {
       
        [Display(Name = "Name")]
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        [Remote("UserAlreadyExistsAsync", "Account", ErrorMessage = "User with this Email already exists")]
        public string Email { get; set; }
        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "Mobile Number")]
        [Required]
        [RegularExpression("([0-9]+)", ErrorMessage = "Please enter valid Number")]
        [Remote("PhoneAlreadyExists", "Account", ErrorMessage = "Phone number already exists")]
        public string MobilePhoneNumber { get; set; }

        [Display(Name = "News letters")]
        public bool NewsLetterSubscription { get; set; }


        [Display(Name = "User Type")]
        public UserTypes UserTypes { get; set; } = UserTypes.Lawyers; //The ability to have auto property initializers is included since C# 6.0 Default value..

        [Display(Name = "User Channel")]
        public UserChannel UserChannel { get; set; } = UserChannel.WebSite;

        //[Required]
        //[Display(Name = "Security Code ")]
        //[MaxLength(11), MinLength(9)]
        //[Remote("ValidateSecurityCodeAsync", "Account", ErrorMessage = "Security Code is not valid")]
        public string SecurityCode { get; set; } 
    }
}
