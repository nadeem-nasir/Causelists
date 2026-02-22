using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IProvinceRepository
    {
        Task<dto.Province> GetByIdAsync(int id);
        Task<IEnumerable<dto.Province>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Province>> GetAllAsync();
        Task<int?> InsertAsync(dto.Province entityToInsert);
        Task<int?> UpdateAsync(dto.Province entityToUpdate);
        Task<int> DeleteAsync(int id);

    }
}
