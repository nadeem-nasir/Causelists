using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Text;

namespace Causelists.Service.Interfaces
{
    public interface IOrganizationLawyerService : IServiceBase
    {
        Task<dto.RepositoryActionResult<dto.OrganizationLawyer>> DeleteAsync(int id);
        Task<dto.OrganizationLawyer> GetByIdAsync(int id);
        Task<IEnumerable<dto.OrganizationLawyer>> GetOrganizationLawyerAllAsync();
        Task<IEnumerable<dto.OrganizationLawyer>> GetWhereAsync(object filters);
        Task<int?> InsertOrganizationLawyerAsync(dto.OrganizationLawyer OrganizationLawyer);
        Task<dto.RepositoryActionResult<dto.OrganizationLawyer>> UpdateOrganizationLawyerAsync(dto.OrganizationLawyer OrganizationLawyer);

    }
}
