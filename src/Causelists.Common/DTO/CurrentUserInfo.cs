using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Causelists.Common.DTO
{
    public class CurrentUserInfo:BaseDTO
    {
        public string CurrentUserFullName { get; set; }
        public string CurrentUserName { get; set; }
        public string CurrentUserEmail { get; set; }
        public int  CurrentUserId { get; set; }
        public DateTime CurrentUserExpiryDateTime { get; set; }
        public bool IsCurrentUserExpiry { get; set; }
        public bool IsCurrentUserCorporateClient { get; set; }
        public bool IsCurrentUserLawyersOrClerk { get; set; }
        public bool IsDisplayPurchaseMessage { get; set; }
        public bool IsCurrentUserAdmin { get; set; }
        //userType
        //User rights , Roles
        //IdentityRole
    }

    public class UpdateUserPurchaseInfo
    {

        [Required]
        [Display(Name = "Security Code ")]
        [MaxLength(11), MinLength(9)]  
        public string SecurityCode { get; set; }
    }
}

/*  [Remote("ValidateSecurityCodeAsync", "Account", ErrorMessage = "Security Code is not valid")]*/
