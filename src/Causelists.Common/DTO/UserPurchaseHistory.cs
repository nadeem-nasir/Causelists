using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Causelists.Common.DTO
{
    [Table("UserPurchaseHistory")]
    public  class UserPurchaseHistory: BaseDTO
    {
        [Key]      
        public int UserPurchaseHistoryId { get; set; }
        public int IdentityUserId { get; set; }
        public int ModifiedSuperAdminId { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
        public int ExtensionPeriodInMonth { get; set; }
    }
}
