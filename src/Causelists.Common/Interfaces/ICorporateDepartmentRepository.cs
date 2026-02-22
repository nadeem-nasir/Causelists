using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ICorporateDepartmentRepository
    {
        Task<dto.CorporateDepartment> GetByIdAsync(int id);
        Task<IEnumerable<dto.CorporateDepartment>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CorporateDepartment>> GetAllAsync();
        Task<int?> InsertAsync(dto.CorporateDepartment entityToInsert);
        Task<int?> UpdateAsync(dto.CorporateDepartment entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.CorporateDepartment>> GetAllDepartmentBYClientUserIdAsync(int clientIdentityUserId);
        Task<IEnumerable<dto.CorporateDepartment>> GetOnlyDepartmentBYClientUserIdAsync(int clientIdentityUserId);
        Task<int?> MergeAsync(dto.CorporateDepartment department);
    }
}
