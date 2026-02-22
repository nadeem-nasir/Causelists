using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ICaseTypeRepository
    {
        Task<dto.CaseType> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseType>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CaseType>> GetAllAsync();
        Task<int?> InsertAsync(dto.CaseType entityToInsert);
        Task<int?> UpdateAsync(dto.CaseType entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
