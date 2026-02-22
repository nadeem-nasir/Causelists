using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ITypeOfCaseRepository
    {
        Task<dto.TypeOfCase> GetByIdAsync(int id);
        Task<IEnumerable<dto.TypeOfCase>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.TypeOfCase>> GetAllAsync();
        Task<int?> InsertAsync(dto.TypeOfCase entityToInsert);
        Task<int?> UpdateAsync(dto.TypeOfCase entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
