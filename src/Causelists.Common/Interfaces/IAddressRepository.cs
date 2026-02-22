using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IAddressRepository
    {
        Task<dto.Address> GetByIdAsync(int id);
        Task<IEnumerable<dto.Address>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.Address>> GetAllAsync();
        Task<int?> InsertAsync(dto.Address entityToInsert);
        Task<int?> UpdateAsync(dto.Address entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<int> UpdatePartialAsync(string sql, object param = null);

    }
}
