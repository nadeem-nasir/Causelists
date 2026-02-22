using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface IClientService : IServiceBase
    {

        Task<dto.Client> GetClientByIdAsync(int id);

        Task<IEnumerable<dto.Client>> GetClientWhereAsync(object filters);

        Task<IEnumerable<dto.Client>> GetClientAllAsync(int lawyerId);
        
        Task<int?> InsertClientAsync(dto.Client client);
        Task<IEnumerable<dto.Client>> GetAllAsync(int clientTypeId, int lawyerId);
        //Task<int?> UpdateClientAsync(dto.Client client);
        Task<dto.RepositoryActionResult<dto.Client>> UpdateClientAsync(dto.Client client);

        Task<dto.RepositoryActionResult<dto.Client>> DeleteClientAsync(int id);
        Task<IEnumerable<dto.Client>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.ClientDepartment>> GetClientDepartmentByClientIdAsync(int clientId);
        Task<IEnumerable<dto.ClientsWithPendingAmounts>> GetClientsWithPendingAmounts(int Id);
        Task<IEnumerable<dto.Client>> GetListPagedAsync(int lawyerId, int pageNumber, int pageSize);
        Task<int?> InsertClientDepartmentAsync(dto.ClientDepartment clientDepartment);
        Task<dto.Client> GetClientByUserIdAsync(int userId);
        Task<dto.Client> GetclientByPhoneNumberAsync(int lawyerId, string phoneNumber1, string phoneNumber2);
        Task<dto.Client> GetclientDepartmentByPhoneNumberAsync(int lawyerId, int clientId, string phoneNumber1, string phoneNumber2);
    }
}
