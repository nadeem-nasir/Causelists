using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IEmailRepository
    {
        Task<dto.Email> GetByIdAsync(int id);
        Task<IEnumerable<dto.Email>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Email>> GetAllAsync();
        Task<int?> InsertAsync(dto.Email entityToInsert);
        Task<int?> UpdateAsync(dto.Email entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<int> UpdatePartialAsync(string sql, object param = null);
    }
}
