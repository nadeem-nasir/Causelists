using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IUserDeviceRepository
    {
        Task<dto.UserDevice> GetByIdAsync(int id);
        Task<IEnumerable<dto.UserDevice>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.UserDevice>> GetAllAsync();
        Task<int?> InsertAsync(dto.UserDevice entityToInsert);
        Task<int?> UpdateAsync(dto.UserDevice entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.UserDevice>> GetWhereAsync(string query, object filters);
        
        Task<IEnumerable<dto.UserDevice>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
    }
}
