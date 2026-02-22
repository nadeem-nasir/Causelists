using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IUserPurchaseHistoryRepository
    {
        Task<dto.UserPurchaseHistory> GetByIdAsync(int id);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetWhereAsync(string query, object filters);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetAllAsync();
        Task<int?> InsertAsync(dto.UserPurchaseHistory entityToInsert);
        Task<int?> UpdateAsync(dto.UserPurchaseHistory entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
    }
}
