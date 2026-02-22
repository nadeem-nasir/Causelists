using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IClerckRepository
    {
        Task<dto.Clerck> GetByIdAsync(int id);
        Task<IEnumerable<dto.Clerck>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Clerck>> GetWhereAsync(string query, object filters);
        Task<IEnumerable<dto.Clerck>> GetAllAsync();
        Task<int?> InsertAsync(dto.Clerck entityToInsert);
        Task<int?> UpdateAsync(dto.Clerck entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.Clerck>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.Clerck>> GetClerck(string query, object filters);
       Task<int?> UpdateAsync(dto.ClerckResetInfo entityToUpdate);
    }
}
