using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ICountryRepository
    {
        Task<dto.Country> GetByIdAsync(int id);
        Task<IEnumerable<dto.Country>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Country>> GetAllAsync();
        Task<int?> InsertAsync(dto.Country entityToInsert);
        Task<int?> UpdateAsync(dto.Country entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
