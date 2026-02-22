using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    
    public partial class ClientsWithPendingAmounts :BaseDTO
    {
        
        public int CaseId { get; set; }
        public string CaseName { get; set; }
        public DateTime? CaseNextDate { get; set; }
        public decimal CaseRemainingAmount { get; set; }
        public string CaseProceeding { get; set; }
        public DateTime? CasePreviousDate { get; set; }
        public string ClientName { get; set; }
        public int? ClientId { get; set; }
        public int LawyerId { get; set; }        
        public decimal? CaseNextAmount { get; set; }
        public Phone ClientPhone { get; set; }
    }  
}

