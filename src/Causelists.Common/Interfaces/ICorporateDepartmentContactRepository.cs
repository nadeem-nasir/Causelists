using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ICorporateDepartmentContactRepository
    {
        Task<dto.CorporateDepartmentContact> GetByIdAsync(int id);
        Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(string sql , object filters);
        Task<IEnumerable<dto.CorporateDepartmentContact>> GetAllAsync();
        Task<int?> InsertAsync(List<dto.CorporateDepartmentContact> entityToInsert);
        Task<int?> UpdateAsync(List<dto.CorporateDepartmentContact> entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<int?> InsertAsync(dto.CorporateDepartmentContact contactList);
        Task<int?> UpdateAsync(dto.CorporateDepartmentContact entityToUpdate);
    }
}
