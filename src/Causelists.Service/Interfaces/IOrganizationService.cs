using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Service.Interfaces
{
   public interface IOrganizationService : IServiceBase
    {

        Task<dto.Organization> GetByIdAsync(int id);

        Task<IEnumerable<dto.Organization>> GetWhereAsync(object filters);

        Task<IEnumerable<dto.Organization>> GetAllAsync();

        Task<int?> InsertAsync(dto.Organization organization);

        Task<int?> UpdateAsync(dto.Organization organization);

        Task<dto.RepositoryActionResult<dto.Organization>> DeleteAsync(int id);
    }
}
