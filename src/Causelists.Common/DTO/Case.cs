using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("Case")]
    public partial class Case :BaseDTO
    {
        public Case()
        {
            CaseHearingHistory = new HashSet<CaseHearingHistory>();
            CasePayment = new HashSet<CasePayment>();
            LawyerCase = new HashSet<LawyerCase>();
            TypeOfCase = new HashSet<TypeOfCase>();
        }

        [Key]
        public int CaseId { get; set; }
        
        public int? CaseClientDepartmentId { get; set; }
        public string CaseName { get; set; }

        [Editable(false)]
        public string CaseCourtName { get; set; }
        public int? CaseCourtId { get; set; }
        [Editable(false)]
        public Court CaseCourt { get; set; }

        [Editable(false)]
        public Client CaseClient { get; set; }

        public string CaseProceeding { get; set; }
        public DateTime? CasePreviousDate { get; set; }
        public DateTime? CaseNextDate { get; set; }
        public DateTime? CaseCreationDate { get; set; }
        public DateTime? CaseCloseDate { get; set; }
        public string CaseDescriptions { get; set; }
        public DateTime? CaseDeletedDate { get; set; }
        public decimal? CaseSettledAmount { get; set; }
        public string CaseShelfNumber { get; set; }
        public string CaseOppositCounselPhone { get; set; }
        public string CaseOppositCounselName { get; set; }
        public bool? CaseIsSensitive { get; set; }
        public DateTime? CaseReminderDateTime { get; set; }
        public int? CaseStatusId { get; set; }
        public decimal? CaseRemainingAmount { get; set; }
        public int? CaseClientId { get; set; }
        public virtual ICollection<CaseHearingHistory> CaseHearingHistory { get; set; }
        public virtual ICollection<CasePayment> CasePayment { get; set; }
        public virtual ICollection<LawyerCase> LawyerCase { get; set; }
        public virtual ICollection<TypeOfCase> TypeOfCase { get; set; }
        public virtual CaseStatus CaseStatus { get; set; }
        public virtual ClientDepartment CaseClientDepartment { get; set; }
        
        [Editable(false)]
        public int LawyerId { get; set; }
        [Editable(false)]
        public int? CaseClerckId { get; set; }
        [Editable(false)]
        public string CaseClerckName { get; set; }
        /// <summary>
        /// only for pagging
        /// </summary>
        [Editable(false)]
        public int TotalCount { get; set; }
        [Editable(false)]
        public virtual string CourtCityName { get; set; }
        
    }
    public class CasesCount {
        public int Total { get; set; }
        public int Weekly { get; set; }
        public int Monthly { get; set; }
    }

    //Model for change court 

    public class CaseChangeCourt
    {
        public CaseChangeCourt()
        {
            SelectedCaseList = new HashSet<Case>();
        }
        public Court CurrentSelectedCourt { get; set; }
        public Court NewSelectedCourt { get; set; }
        public virtual ICollection<Case> SelectedCaseList { get; set; }

    }

    public class CaseChangeCourtSingle
    {
        public int CourtId { get; set; }
        public string  NewCourtName { get; set; }
        
    }

    //Case import and export dto

    public class CaseInfoImportExportDto
    {

        public string PreviousDate  { get; set; }
        public string CaseTitle { get; set; }
        public string Court { get; set; }
        public string Proceedings { get; set; }
        public string NextDate { get; set; }
        //public string ClientType { get; set; }
        public string ClientName { get; set; }
        public string ClientPhone1 { get; set; }
        public string ClientPhone2 { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentContactPerson { get; set; }
        public string DepartmentPhone1 { get; set; }
        public string DepartmentPhone2 { get; set; }
    }

    public class CaseInfoSearchDto
    {

        [Key]
        public int CaseId { get; set; }
        public int? CaseClientDepartmentId { get; set; }
        public string CaseName { get; set; }
        [Editable(false)]
        public string CaseCourtName { get; set; }
        public int? CaseCourtId { get; set; }
        public string CaseProceeding { get; set; }
        public DateTime? CasePreviousDate { get; set; }
        public DateTime? CaseNextDate { get; set; }
        public DateTime? CaseCreationDate { get; set; }
        public DateTime? CaseCloseDate { get; set; }
        public string CaseDescriptions { get; set; }
        public DateTime? CaseDeletedDate { get; set; }
        public decimal? CaseSettledAmount { get; set; }
        public string CaseShelfNumber { get; set; }
        public string CaseOppositCounselPhone { get; set; }
        public string CaseOppositCounselName { get; set; }
        public bool? CaseIsSensitive { get; set; }
        public DateTime? CaseReminderDateTime { get; set; }
        public int? CaseStatusId { get; set; }
        public decimal? CaseRemainingAmount { get; set; }
        public int? CaseClientId { get; set; }
        public Lawyer LawyerInfo { get; set; }


    }
}

