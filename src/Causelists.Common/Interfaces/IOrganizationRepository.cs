
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IOrganizationRepository
    {
        Task<dto.Organization> GetByIdAsync(int id);
        Task<IEnumerable<dto.Organization>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Organization>> GetAllAsync();
        Task<int?> InsertAsync(dto.Organization organization);
        Task<int?> UpdateAsync(dto.Organization organization);
        Task<int> DeleteAsync(int id);
    }
}
