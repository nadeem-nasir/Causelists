using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface ICaseHearingHistoryService : IServiceBase
    {
        Task<dto.CaseHearingHistory> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseHearingHistory>> GetCaseHearingHistoryAllAsync();
        Task<dto.RepositoryActionResult<dto.CaseHearingHistory>> DeleteAsync(int id);
        Task<IEnumerable<dto.CaseHearingHistory>> GetWhereAsync(object filters);
        Task<int?> InsertCaseHearingHistoryAsync(dto.CaseHearingHistory caseHearingHistory);
        Task<dto.RepositoryActionResult<dto.CaseHearingHistory>> UpdateCaseHearingHistoryAsync(dto.CaseHearingHistory caseHearingHistory);
        Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int caseId, int pageNumber, int pageSize);
    }
}
