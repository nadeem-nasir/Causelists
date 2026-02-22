using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ICityRepository
    {

        Task<dto.City> GetByIdAsync(int id);
        Task<IEnumerable<dto.City>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.City>> GetWhereAsync(string query, object filters);
        Task<IEnumerable<dto.City>> GetAllAsync();
        Task<int?> InsertAsync(dto.City entityToInsert);
        Task<int?> UpdateAsync(dto.City entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.City>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);

    }
}
