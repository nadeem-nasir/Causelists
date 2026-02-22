using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("ClientType")]
    public partial class ClientType :BaseDTO
    {
        public ClientType()
        {
            Client = new HashSet<Client>();
        }

        [Key]
        public int ClientTypeId { get; set; }
        public string ClientTypeName { get; set; } 

        public virtual ICollection<Client> Client { get; set; }
    }
}
