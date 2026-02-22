using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface INoteService : IServiceBase
    {
        Task<dto.Note> GetByIdAsync(int id);
        Task<IEnumerable<dto.Note>> GetNoteAllAsync();
        Task<dto.RepositoryActionResult<dto.Note>> DeleteAsync(int id);
        Task<IEnumerable<dto.Note>> GetWhereAsync(object filters);
        Task<int?> InsertNoteAsync(dto.Note Note);
        Task<dto.RepositoryActionResult<dto.Note>> UpdateNoteAsync(dto.Note Note);
        Task<IEnumerable<dto.Note>> GetNoteAllAsync(int lawyerId);
        Task<IEnumerable<dto.Note>> GetNoteAllAsync(int lawyerId, int caseId);
        Task<int?> InsertNoteAsync(List<dto.NotePicture> notePicture);
        //Task<IEnumerable<dto.Note>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        //Task<IEnumerable<dto.Note>> GetListPagedAsync(int caseId, int pageNumber, int pageSize);
    }
}
