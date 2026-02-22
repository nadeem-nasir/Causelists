using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Causelists.Common.DTO
{
    [Table("CaseSchedule")]
    public class CaseSchedule : BaseDTO
    {
        [Key]
        public int CaseScheduleId { get; set; }
        public int CaseScheduleTypeId { get; set; }
        public int CaseDepartmentId { get; set; }
        public DateTime CaseNextScheduleDateTime { get; set; }
        [Editable(false)]
        public ClientDepartment ClientDepartment { get; set; }
        public CaseScheduleType caseScheduleType { get; set; }
    }


    public class ClientScheduleList : BaseDTO
    {
        public ClientScheduleList()
        {
            CaseSchedule = new HashSet<CaseSchedule>();
        }
        public ICollection<CaseSchedule> CaseSchedule { get; set; }
    }

    /// <summary>
    /// send email to clients
    /// </summary>
    public class ScheduleInfoEmailDTO
    {
        public ScheduleInfoEmailDTO()
        {
            CaseInfo = new List<Case>();
        }
        public int ClientDepartmentId { get; set; }
        public int ClientId { get; set; }
        public string DepartmentContactPerson { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentEmail { get; set; }
        public string DepartmentPhone { get; set; }
        public string DepartmentPhone2 { get; set; }
        public string DepartmentDescription { get; set; }
        public Lawyer LawyerInfo { get; set; }
        public Client ClientInfo { get; set; }
        public CaseSchedule ScheduleInfo { get; set; }
        public CaseScheduleType CaseScheduleTypeInfo { get; set; }
        public List<Case> CaseInfo { get; set; }
    }

    //public class DailyCauselistEmailDTO
    //{
    //    public DailyCauselistEmailDTO()
    //    {
    //        CaseInfo = new List<Case>();
    //    }
    //    public Lawyer LawyerInfo { get; set; }
    //    public List<Case> CaseInfo { get; set; }
    //}

    public class DailyCauselistEmailDTO
    {
        public DailyCauselistEmailDTO()
        {
            CaseInfo = new List<Case>();
        }
        public int LawyerId { get; set; }
        public string LawyerName { get; set; }
        public string LawyerQualifications { get; set; }
        public string LawyerServices { get; set; }
        public string LawyerExperience { get; set; }
        public int? LawyerAddressId { get; set; }
        public int? LawyerEmailId { get; set; }
        public int? LawyerPhoneId { get; set; }
        public string EmailValue { get; set; }
        public List<Case> CaseInfo { get; set; }

    }
    //public class CaseScheduleInfoDTO
    //{
    //    public int CaseId { get; set; }
    //    public int? CaseClientDepartmentId { get; set; }
    //    public string CaseName { get; set; }
    //    public string CaseCourtName { get; set; }
    //    public string CaseProceeding { get; set; }
    //    public DateTime? CasePreviousDate { get; set; }
    //    public DateTime? CaseNextDate { get; set; }
    //}
}


