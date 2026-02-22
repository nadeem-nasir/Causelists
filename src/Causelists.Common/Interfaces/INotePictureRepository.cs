using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface INotePictureRepository
    {
        Task<dto.NotePicture> GetByIdAsync(int id);
        Task<IEnumerable<dto.NotePicture>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.NotePicture>> GetAllAsync();
        Task<int?> InsertAsync(dto.NotePicture entityToInsert);
        Task<int?> UpdateAsync(dto.NotePicture entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<int> InsertAsync(List<dto.NotePicture> notePicture);
    }
}
