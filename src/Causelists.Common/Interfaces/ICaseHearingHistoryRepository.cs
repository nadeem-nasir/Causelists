using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ICaseHearingHistoryRepository
    {
        Task<dto.CaseHearingHistory> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseHearingHistory>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CaseHearingHistory>> GetAllAsync();
        Task<int?> InsertAsync(dto.CaseHearingHistory entityToInsert);
        Task<int?> UpdateAsync(dto.CaseHearingHistory entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int caseId, int pageNumber, int pageSize);
    }
}
