using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IPhoneRepository
    {
        Task<dto.Phone> GetByIdAsync(int id);
        Task<IEnumerable<dto.Phone>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Phone>> GetAllAsync();
        Task<int?> InsertAsync(dto.Phone entityToInsert);
        Task<int?> UpdateAsync(dto.Phone entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<int> UpdatePartialAsync(string sql, object param = null);
    }
}
