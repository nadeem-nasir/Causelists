using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface IClerckService : IServiceBase
    {
        Task<dto.Clerck> GetByIdAsync(int id);
        Task<IEnumerable<dto.Clerck>> GetClerckAllAsync();
        Task<dto.RepositoryActionResult<dto.Clerck>> DeleteAsync(int id);
        Task<IEnumerable<dto.Clerck>> GetWhereAsync(object filters);
        Task<int?> InsertClerckAsync(dto.Clerck clerck);
        //Task<int?> UpdateClerckAsync(dto.Clerck clerck);
        Task<dto.RepositoryActionResult<dto.Clerck>> UpdateClerckAsync(dto.Clerck clerck);
        Task<IEnumerable<dto.Clerck>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<dto.Clerck> GetClerckByIdentityUserId(int identityUserId);
        Task<dto.RepositoryActionResult<dto.Clerck>> UpdateClerckAsync(dto.ClerckResetInfo clerck);
        Task<IEnumerable<dto.Clerck>> GetClerckAllByLawyerIdAsync(int lawyerId);
    }
}
