using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface INoteRepository
    {
        Task<dto.Note> GetByIdAsync(int id);
        Task<IEnumerable<dto.Note>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Note>> GetAllAsync();
        Task<int?> InsertAsync(dto.Note entityToInsert);
        Task<int?> UpdateAsync(dto.Note entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.Note>> GetAllAsync(int lawyerId);
        Task<IEnumerable<dto.Note>> GetAllAsync(int lawyerId, int caseId);
        Task<int> InsertAsync(List<dto.NotePicture> notePicture);

    }
}
