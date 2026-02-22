using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IOrganizationLawyerRepository
    {
        Task<dto.OrganizationLawyer> GetByIdAsync(int id);
        Task<IEnumerable<dto.OrganizationLawyer>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.OrganizationLawyer>> GetAllAsync();
        Task<int?> InsertAsync(dto.OrganizationLawyer entityToInsert);
        Task<int?> UpdateAsync(dto.OrganizationLawyer entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
