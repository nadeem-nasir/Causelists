using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IClientRepository
    {
        Task<dto.Client> GetByIdAsync(int id);
        Task<IEnumerable<dto.Client>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Client>> GetAllAsync(int lawyerId);
        Task<int?> InsertAsync(dto.Client entityToInsert);
        Task<int?> UpdateAsync(dto.Client entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.Client>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.Client>> GetAllAsync(int clientTypeId, int lawyerId);
        Task<IEnumerable<dto.Client>> GetWhereAsync(string sql, object filters);
        Task<IEnumerable<dto.ClientsWithPendingAmounts>> GetClientsWithPendingAmounts(int Id);
        Task<IEnumerable<dto.Client>> GetListPagedAsync(int lawyerId, int pageNumber, int pageSize);
        Task<dto.Client> GetclientByPhoneNumberAsync(int lawyerId, string phoneNumber1, string phoneNumber2);
        Task<dto.Client> GetclientDepartmentByPhoneNumberAsync(int lawyerId, int clientId, string phoneNumber1, string phoneNumber2);
    }
}
