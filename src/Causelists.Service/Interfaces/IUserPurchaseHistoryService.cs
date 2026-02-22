using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Text;

namespace Causelists.Service.Interfaces
{
    public interface IUserPurchaseHistoryService : IServiceBase
    {
        Task<dto.UserPurchaseHistory> GetByIdAsync(int id);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetUserPurchaseHistoryAllAsync();
        Task<dto.RepositoryActionResult<dto.UserPurchaseHistory>> DeleteAsync(int id);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetWhereAsync(string query, object filters);
        Task<int?> InsertUserPurchaseHistoryAsync(dto.UserPurchaseHistory UserPurchaseHistory);
        //Task<int?> UpdateUserPurchaseHistoryAsync(dto.UserPurchaseHistory UserPurchaseHistory);
        Task<dto.RepositoryActionResult<dto.UserPurchaseHistory>> UpdateUserPurchaseHistoryAsync(dto.UserPurchaseHistory UserPurchaseHistory);
        Task<IEnumerable<dto.UserPurchaseHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
    }
}
