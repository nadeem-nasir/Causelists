using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Service.Interfaces
{
    public interface ICaseService : IServiceBase
    {
        Task<int?> InsertCaseAsync(dto.Case caseInfo);
        Task<dto.Case> GetByIdAsync(int id);
        Task<IEnumerable<dto.CasesCount>> GetCounts(int Id);
        Task<dto.RepositoryActionResult<dto.Case>> UpdateCaseAsync(dto.Case caseInfo);
        Task<IEnumerable<dto.Case>> GetCaseAllAsync();
        Task<IEnumerable<dto.Case>> GetCauselistAllAsync();

        Task<IEnumerable<dto.Case>> GetByCaseNextDate(DateTime casedate, int Id);
        Task<IEnumerable<dto.Case>> GetByCasePendingNextDate(DateTime casedate, int Id);

        Task<IEnumerable<dto.Case>> GetByCaseIsSensitive(int Id);
        Task<IEnumerable<dto.Case>> getByLatest(int Id);
        Task<IEnumerable<dto.Case>> GetCaseFilter(DateTime caseDateFirst, int Id, int page, int pageSize);
        Task<IEnumerable<dto.Client>> GetClients(int clientTypeId, int Id);
        Task<IEnumerable<dto.Case>> GetAllByLawyerIdAsync(int lawyerId, int page, int pageSize, string searchString = "");
        Task<IEnumerable<dto.Case>> GetAllCloseCasesByLawyerIdAsync(int lawyerId, int page, int pageSize);
        Task<IEnumerable<dto.Case>> GetByCaseCourtId(int lawyerId, int courtId);
        Task<dto.RepositoryActionResult<dto.CaseChangeCourt>> ChangeCaseCourtAsync(dto.CaseChangeCourt entityToUpdate);
        Task<dto.RepositoryActionResult<dto.ClientsWithPendingAmounts>> UpdateCaseWithPendingAmountAsync(dto.ClientsWithPendingAmounts entityToUpdate);
        Task<IEnumerable<dto.Case>> GetAllByDepartmentClientIdAsync(int clientId, int pageNumber, int pageSize, int departmentId = 0);
        Task<dto.RepositoryActionResult<dto.Case>> DeleteAsync(int id);
        Task<int?> ImportCaseAsync(int lawyerId, ICollection<dto.CaseInfoImportExportDto> caseInfoList);
        Task<IEnumerable<dto.CaseInfoSearchDto>> GetAllCasesByPhoneNumberAsync(string phoneNumber, int lawyerId = 0);
        Task<int?> MarkCaseCloseAsync(int caseId);
        Task<IEnumerable<dto.Case>> GetByClientIdAsync(int id);
        Task<dto.RepositoryActionResult<dto.CaseChangeCourt>> ChangeCaseCourtAsync(int lawyerId, int caseId, dto.CaseChangeCourtSingle entityToUpdate);
        Task<IEnumerable<dto.DailyCauselistEmailDTO>> GetByCaseNextDate(DateTime casedate);
    }
}
