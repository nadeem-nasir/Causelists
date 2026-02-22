using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Text;

namespace Causelists.Service.Interfaces
{
    public interface ICaseScheduleService : IServiceBase
    {
        Task<dto.CaseSchedule> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseSchedule>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CaseSchedule>> GetAllAsync();
        Task<IEnumerable<dto.CaseSchedule>> GetAllAsync(int lawyerId, int clientId);
        IEnumerable<dto.ScheduleInfoEmailDTO> GetAllByScheduleTypeAsync(int caseScheduleTypeId);
        Task<int?> InsertAsync(dto.CaseSchedule caseSchedule);
        Task<int?> UpdateAsync(dto.CaseSchedule caseSchedule);
        Task<dto.RepositoryActionResult<dto.CaseSchedule>> DeleteAsync(int id);
        Task<int?> InsertAsync(ICollection<dto.CaseSchedule> caseSchedule);
        IEnumerable<dto.ScheduleInfoEmailDTO> SentAllCasesByDepartmentId(int caseDepartmentId);
    }
}
