using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface IPictureRepository
    {
        Task<dto.Picture> GetByIdAsync(int id);
        Task<IEnumerable<dto.Picture>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Picture>> GetAllAsync();
        Task<int?> InsertAsync(dto.Picture entityToInsert);
        Task<int?> UpdateAsync(dto.Picture entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
