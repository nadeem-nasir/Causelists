using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Text;
namespace Causelists.Service.Interfaces
{
    public interface ICaseScheduleTypeService :IServiceBase
    {
        Task<dto.CaseScheduleType> GetByIdAsync(int id);

        Task<IEnumerable<dto.CaseScheduleType>> GetWhereAsync(object filters);

        Task<IEnumerable<dto.CaseScheduleType>> GetAllAsync();

        Task<int?> InsertAsync(dto.CaseScheduleType caseScheduleType);

        Task<int?> UpdateAsync(dto.CaseScheduleType caseScheduleType);

        Task<dto.RepositoryActionResult<dto.CaseScheduleType>> DeleteAsync(int id);
    }
}
