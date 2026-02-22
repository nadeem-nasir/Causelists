using System;
using System.Collections.Generic;
using System.Text;
using dto = Causelists.Common.DTO;
using Causelists.Repository;
using System.Threading.Tasks;

namespace Causelists.Service.Interfaces
{
   public  interface ICorporateDepartmentService: IServiceBase
    {
        Task<dto.CorporateDepartment> GetByIdAsync(int id);
        Task<IEnumerable<dto.CorporateDepartment>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CorporateDepartment>> GetAllAsync();
        Task<int?> InsertAsync(dto.CorporateDepartment entityToInsert);
        Task<int?> UpdateAsync(dto.CorporateDepartment entityToUpdate);
        Task<IEnumerable<dto.CorporateDepartment>> GetAllDepartmentBYClientUserIdAsync(int clientIdentityUserId);
        Task<IEnumerable<dto.CorporateDepartment>> GetOnlyDepartmentBYClientUserIdAsync(int clientIdentityUserId);
        Task<dto.RepositoryActionResult<dto.CorporateDepartment>> MergeAsync(dto.CorporateDepartment department);
        //Task<int> DeleteAsync(int id);

    }
}
