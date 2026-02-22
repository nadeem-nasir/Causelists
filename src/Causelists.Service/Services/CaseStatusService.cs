
using System;
using System.Collections.Generic;
using System.Text;
using Causelists.Service.Interfaces;
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;


namespace Causelists.Service.Services
{
    public class CaseStatusService : ServiceBase,ICaseStatusService
    {
        private readonly ICaseStatusRepository _caseStatusRepository;

        public CaseStatusService(ICaseStatusRepository caseStatusRepository)
        {
            this._caseStatusRepository = caseStatusRepository;
        }

        public async Task<IEnumerable<dto.CaseStatus>> GetCaseStatusAllAsync()
        {
            return await _caseStatusRepository.GetAllAsync();
        }

        public async Task<dto.CaseStatus> GetByIdAsync(int id)
        {
            return await _caseStatusRepository.GetByIdAsync(id);
        }

    }
}
