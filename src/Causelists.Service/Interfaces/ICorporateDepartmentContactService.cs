using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
   public  interface ICorporateDepartmentContactService: IServiceBase
    {
        Task<int?> UpdateAsync(List<dto.CorporateDepartmentContact> entityToUpdate);
        Task<int?> InsertAsync(List<dto.CorporateDepartmentContact> entityToInsert);
        Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(int departmentId);
        Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(object filters);
        Task<dto.CorporateDepartmentContact> GetByIdAsync(int id);
        Task<int?> InsertAsync(dto.CorporateDepartmentContact contactList);
        Task<int?> UpdateAsync(dto.CorporateDepartmentContact entityToUpdate);
    }
}
