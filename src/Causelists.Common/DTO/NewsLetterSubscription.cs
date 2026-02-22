using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("NewsLetterSubscription")]
    public partial class NewsLetterSubscription :BaseDTO
    {
        [Key]
        public int NewsLetterSubscriptionId { get; set; }
        public Guid NewsLetterSubscriptionGuid { get; set; } = Guid.NewGuid();
        public string NewsLetterSubscriptionEmail { get; set; }
        public bool NewsLetterSubscriptionActive { get; set; }
        public DateTime NewsLetterSubscriptionCreatedOnUtc { get; set; }
    }
}
