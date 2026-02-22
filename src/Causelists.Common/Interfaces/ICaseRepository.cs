using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ICaseRepository
    {
        Task<dto.Case> GetByIdAsync(int id);
        Task<IEnumerable<dto.CasesCount>> GetCounts(int Id);
        Task<IEnumerable<dto.Case>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Case>> GetAllAsync();
        Task<int?> InsertAsync(dto.Case entityToInsert);
        Task<int?> UpdateAsync(dto.Case entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.Case>> GetByCaseNextDate(DateTime casedate, int Id);

        Task<IEnumerable<dto.Case>> GetByCasePendingNextDate(DateTime casedate, int Id);

        Task<IEnumerable<dto.Case>> GetByCaseIsSensitive(int Id);
        Task<IEnumerable<dto.Case>> getByLatest(int Id);
        Task<IEnumerable<dto.Case>> GetCaseFilter(DateTime caseDateFirst,  int Id, int page, int size);
        Task<IEnumerable<dto.Client>> GetClients(int clientTypeId, int Id);
        Task<IEnumerable<dto.Case>> GetAllByLawyerIdAsync(int lawyerId, int page, int pageSize, string searchString = "" );
        Task<IEnumerable<dto.Case>> GetAllCloseCasesByLawyerIdAsync(int lawyerId, int page, int pageSize);
        Task<IEnumerable<dto.Case>> GetByCaseCourtId(int lawyerId, int courtId);
        Task<int?> ChangeCaseCourtAsync(dto.CaseChangeCourt entityToUpdate);
        Task<int?> UpdateCaseWithPendingAmountAsync(dto.ClientsWithPendingAmounts entityToUpdate);
        Task<IEnumerable<dto.Case>> GetAllByDepartmentClientIdAsync(int clientId, int pageNumber, int pageSize, int departmentId = 0);
        //Task<int?> ImportCaseAsync(int lawyerId, ICollection<dto.CaseInfoImportExportDto> caseInfoList);

        Task<IEnumerable<dto.CaseInfoSearchDto>> GetAllCasesByPhoneNumberAsync(string phoneNumber, int lawyerId = 0);
        Task<int?> MarkCaseCloseAsync(int caseId);
        Task<IEnumerable<dto.Case>> GetByClientIdAsync(int caseClientId);
        Task<int?> ChangeCaseCourtAsync(int caseId, int courtId);
        Task<IEnumerable<dto.DailyCauselistEmailDTO>> GetByCaseNextDate(DateTime casedate);
    }
}
