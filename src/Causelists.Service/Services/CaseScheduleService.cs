using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class CaseScheduleService : ServiceBase, ICaseScheduleService
    {
        private readonly ICaseScheduleRepository _caseScheduleRepository;
        public CaseScheduleService(ICaseScheduleRepository caseScheduleRepository)
        {
            this._caseScheduleRepository = caseScheduleRepository;

        }

        public async Task<dto.RepositoryActionResult<dto.CaseSchedule>> DeleteAsync(int id)
        {
            try
            {
                var org = await _caseScheduleRepository.GetByIdAsync(id);
                if (org != null)
                {
                    await _caseScheduleRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.CaseSchedule>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.CaseSchedule>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.CaseSchedule>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.CaseSchedule>> GetAllAsync()
        {
            return await _caseScheduleRepository.GetAllAsync();
        }
        public async Task<IEnumerable<dto.CaseSchedule>> GetAllAsync(int lawyerId, int clientId)
        {
            return await _caseScheduleRepository.GetAllAsync(lawyerId, clientId);
        }

        public IEnumerable<dto.ScheduleInfoEmailDTO> GetAllByScheduleTypeAsync(int caseScheduleTypeId)
        {
            return  _caseScheduleRepository.GetAllByScheduleTypeAsync(caseScheduleTypeId);
        }

        public IEnumerable<dto.ScheduleInfoEmailDTO> SentAllCasesByDepartmentId(int caseDepartmentId)
        {
            return _caseScheduleRepository.SentAllCasesByDepartmentId(caseDepartmentId);
        }

        public async Task<dto.CaseSchedule> GetByIdAsync(int id)
        {
            return await _caseScheduleRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.CaseSchedule>> GetWhereAsync(object filters)
        {
            try
            {
                return await _caseScheduleRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(dto.CaseSchedule CaseSchedule)
        {
            try
            {
                return await _caseScheduleRepository.InsertAsync(CaseSchedule);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int?> InsertAsync(ICollection<dto.CaseSchedule> CaseSchedule)
        {
            try
            {
                return await _caseScheduleRepository.InsertAsync(CaseSchedule);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.CaseSchedule CaseSchedule)
        {
            try
            {
                return await _caseScheduleRepository.UpdateAsync(CaseSchedule);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
