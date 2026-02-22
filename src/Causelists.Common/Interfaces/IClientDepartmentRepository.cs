using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
   public  interface IClientDepartmentRepository
    {
        Task<dto.ClientDepartment> GetByIdAsync(int id);
        Task<IEnumerable<dto.ClientDepartment>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.ClientDepartment>> GetAllAsync();
        Task<int?> InsertAsync(dto.ClientDepartment clientDepartment);
        Task<int?> UpdateAsync(dto.ClientDepartment clientDepartment);
        Task<int?> UpdateAsync(ICollection<dto.ClientDepartment> clientDepartment);
        Task<int> DeleteAsync(int id);
        Task<int?> InsertAsync(ICollection<dto.ClientDepartment> clientDepartment);
        Task<IEnumerable<dto.ClientDepartment>> GetWhereAsync(string sql, object filters);
    }
}
