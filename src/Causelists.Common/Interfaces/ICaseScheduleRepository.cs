using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Common.Interfaces
{
    public interface ICaseScheduleRepository
    {
        Task<dto.CaseSchedule> GetByIdAsync(int id);
        Task<IEnumerable<dto.CaseSchedule>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CaseSchedule>> GetAllAsync();
        Task<IEnumerable<dto.CaseSchedule>> GetAllAsync(int lawyerId, int clientId);
        IEnumerable<dto.ScheduleInfoEmailDTO> GetAllByScheduleTypeAsync(int caseScheduleTypeId);

        Task<int?> InsertAsync(dto.CaseSchedule caseSchedule);
        Task<int?> UpdateAsync(dto.CaseSchedule caseSchedule);
        Task<int> DeleteAsync(int id);
        Task<int?> InsertAsync(ICollection<dto.CaseSchedule> caseSchedule);
        IEnumerable<dto.ScheduleInfoEmailDTO> SentAllCasesByDepartmentId(int caseDepartmentId);
    }
}
