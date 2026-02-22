using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ICaseStatusRepository
    {
        Task<dto.CaseStatus> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseStatus>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CaseStatus>> GetAllAsync();
        Task<int?> InsertAsync(dto.CaseStatus entityToInsert);
        Task<int?> UpdateAsync(dto.CaseStatus entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
