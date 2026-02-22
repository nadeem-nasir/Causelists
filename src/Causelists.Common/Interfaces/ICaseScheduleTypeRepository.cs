using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Common.Interfaces
{
   public  interface ICaseScheduleTypeRepository
    {
        Task<dto.CaseScheduleType> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseScheduleType>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CaseScheduleType>> GetAllAsync();
        Task<int?> InsertAsync(dto.CaseScheduleType caseScheduleType);
        Task<int?> UpdateAsync(dto.CaseScheduleType caseScheduleType);
        Task<int> DeleteAsync(int id);
    }
}
