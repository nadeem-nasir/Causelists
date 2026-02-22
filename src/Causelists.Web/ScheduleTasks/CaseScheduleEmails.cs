using Causelists.Service.Interfaces;
using Causelists.Web.Emails;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;

namespace Causelists.Web.ScheduleTasks
{
    public class CaseScheduleEmails : ICaseScheduleEmails
    {
        private readonly ICaseScheduleService _caseScheduleService;
        private readonly ICaseService _caseService;
        private readonly IEmailSender _emailSender;
        public CaseScheduleEmails(ICaseScheduleService caseScheduleService, IEmailSender emailSender, ICaseService caseService)
        {
            this._caseScheduleService = caseScheduleService;
            this._emailSender = emailSender;
            this._caseService = caseService;
        }
        public void After15days()
        {
            var caseScheduleModels = this._caseScheduleService.GetAllByScheduleTypeAsync(1);
            foreach (var caseScheduleModel in caseScheduleModels)
            {
                try
                {
                    //var model = new Causelists.Common.DTO.ScheduleInfoEmailDTO ();
                    //model = caseScheduleModel;
                    var name = string.IsNullOrWhiteSpace(caseScheduleModel?.DepartmentContactPerson) ? caseScheduleModel?.DepartmentPhone : caseScheduleModel?.DepartmentContactPerson;
                    this._emailSender.SendCaseScheduleEmail(caseScheduleModel?.DepartmentEmail, name, caseScheduleModel);
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }

        public void After30days()
        {
            var caseScheduleModels = this._caseScheduleService.GetAllByScheduleTypeAsync(2);
            foreach (var caseScheduleModel in caseScheduleModels)
            {
                try
                {
                    //dynamic model = new ExpandoObject();
                    //model.data = caseScheduleModel;
                    var name = string.IsNullOrWhiteSpace(caseScheduleModel?.DepartmentContactPerson) ? caseScheduleModel?.DepartmentPhone : caseScheduleModel?.DepartmentContactPerson;
                    this._emailSender.SendCaseScheduleEmail(caseScheduleModel?.DepartmentEmail, name, caseScheduleModel);
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }
        public void After45days()
        {
            var caseScheduleModels = this._caseScheduleService.GetAllByScheduleTypeAsync(3);
            foreach (var caseScheduleModel in caseScheduleModels)
            {
                try
                {
                    //dynamic model = new ExpandoObject();
                    //model.data = caseScheduleModel;
                    var name = string.IsNullOrWhiteSpace(caseScheduleModel?.DepartmentContactPerson) ? caseScheduleModel?.DepartmentPhone : caseScheduleModel?.DepartmentContactPerson;
                    this._emailSender.SendCaseScheduleEmail(caseScheduleModel?.DepartmentEmail, name, caseScheduleModel);
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }
        public void After60days()
        {
            var caseScheduleModels = this._caseScheduleService.GetAllByScheduleTypeAsync(4);
            foreach (var caseScheduleModel in caseScheduleModels)
            {
                try
                {
                    //dynamic model = new ExpandoObject();
                    //model.data = caseScheduleModel;
                    var name = string.IsNullOrWhiteSpace(caseScheduleModel?.DepartmentContactPerson) ? caseScheduleModel?.DepartmentPhone : caseScheduleModel?.DepartmentContactPerson;
                    this._emailSender.SendCaseScheduleEmail(caseScheduleModel?.DepartmentEmail, name, caseScheduleModel);
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }
        public void After90days()
        {
            var caseScheduleModels = this._caseScheduleService.GetAllByScheduleTypeAsync(5);
            foreach (var caseScheduleModel in caseScheduleModels)
            {
                try
                {
                    //dynamic model = new ExpandoObject();
                    //model.data = caseScheduleModel;
                    var name = string.IsNullOrWhiteSpace(caseScheduleModel?.DepartmentContactPerson) ? caseScheduleModel?.DepartmentPhone : caseScheduleModel?.DepartmentContactPerson;
                    this._emailSender.SendCaseScheduleEmail(caseScheduleModel?.DepartmentEmail, name, caseScheduleModel);
                }
                catch (Exception)
                {
                    continue;
                }
            }
        }

        #region daily causelist 
        public void DailyCauseList()
        {
            var dt = System.DateTime.UtcNow.AddMinutes(5);
            var dailyCauseList = this._caseService.GetByCaseNextDate(dt).Result.ToList();
            foreach (var lawyerInfo  in dailyCauseList)
            {            
            try
            {
            this._emailSender.SendDailyCauseListEmail(lawyerInfo.EmailValue , lawyerInfo.LawyerName , lawyerInfo.CaseInfo);
            }
            catch (Exception)
            {
                continue;
            }
          }
        }
        #endregion
    }

    public interface ICaseScheduleEmails
    {
        void After15days();
        void After30days();
        void After45days();
        void After60days();
        void After90days();
        void DailyCauseList();
    }
}
