using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Client")]
    public partial class Client : BaseDTO
    {
        public Client()
        {
            ClientDepartment = new HashSet<ClientDepartment>();
        }
        [Key]
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public string ClientDescriptions { get; set; }
        public int? ClientSortId { get; set; } = 0;
        public int? ClientAddressId { get; set; }
        public int? ClientTypeId { get; set; } = 1;
        public int? ClientEmailId { get; set; }
        public int? ClientPhoneId { get; set; }
        public int? ClientPhoneId2 { get; set; }
        [Editable(false)]
        public string ClientPhoneNumber1 { get; set; }
        [Editable(false)]
        public string ClientPhoneNumber2 { get; set; }

        public virtual Address ClientAddress { get; set; }
        public virtual Email ClientEmail { get; set; }
        public virtual Phone ClientPhone { get; set; }
        public virtual Phone ClientPhone2 { get; set; }
        public virtual ClientType ClientType { get; set; }

        public int? IdentityUserId { get; set; }
        public virtual ICollection<ClientDepartment> ClientDepartment { get; set; }
        [Editable(false)]
        public int LawyerId { get; set; }
        /// <summary>
        /// only for pagging
        /// </summary>
        [Editable(false)]
        public int TotalCount { get; set; }
    }

    
}
