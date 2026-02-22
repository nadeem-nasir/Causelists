using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class CaseHearingHistoryService : ServiceBase, ICaseHearingHistoryService
    {
        private ICaseHearingHistoryRepository _caseHearingHistoryRepository;
        public CaseHearingHistoryService(ICaseHearingHistoryRepository caseHearingHistoryRepository)
        {
            this._caseHearingHistoryRepository = caseHearingHistoryRepository;
        }
        public async Task<dto.RepositoryActionResult<dto.CaseHearingHistory>> DeleteAsync(int id)
        {
            try
            {
                var caseHearingHistory = await _caseHearingHistoryRepository.GetByIdAsync(id);
                if (caseHearingHistory != null)
                {
                    await _caseHearingHistoryRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.CaseHearingHistory>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.CaseHearingHistory>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.CaseHearingHistory>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.CaseHearingHistory> GetByIdAsync(int id)
        {
            return await _caseHearingHistoryRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.CaseHearingHistory>> GetCaseHearingHistoryAllAsync()
        {
            return await _caseHearingHistoryRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.CaseHearingHistory>> GetWhereAsync(object filters)
        {
            try
            {
                return await _caseHearingHistoryRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertCaseHearingHistoryAsync(dto.CaseHearingHistory CaseHearingHistory)
        {
            try
            {
                 return await _caseHearingHistoryRepository.InsertAsync(CaseHearingHistory);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.CaseHearingHistory>> UpdateCaseHearingHistoryAsync(dto.CaseHearingHistory CaseHearingHistory)
        {
            try
            {
                var result = await _caseHearingHistoryRepository.UpdateAsync(CaseHearingHistory);
                if(result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.CaseHearingHistory>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.CaseHearingHistory>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
               return new dto.RepositoryActionResult<dto.CaseHearingHistory>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _caseHearingHistoryRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int caseId, int pageNumber, int pageSize)
        {
            try
            {
                return await _caseHearingHistoryRepository.GetListPagedAsync(caseId,pageNumber, pageSize);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
