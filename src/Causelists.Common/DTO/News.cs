using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Causelists.Common.DTO
{
    [Table("News")]
    public partial class News :BaseDTO
    {
        [Key]
        public int NewsId { get; set; }
        public string NewsTitle { get; set; }
        public string NewsShort { get; set; }
        public string NewsFull { get; set; }
        public bool NewsPublished { get; set; }
        public DateTime? NewsStartDateUtc { get; set; }
        public DateTime? NewsEndDateUtc { get; set; }
        public DateTime NewsCreatedOnUtc { get; set; }
    }
}
