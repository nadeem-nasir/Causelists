using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IClientTypeRepository
    {
        Task<dto.ClientType> GetByIdAsync(int id);
        Task<IEnumerable<dto.ClientType>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.ClientType>> GetAllAsync();
        Task<int?> InsertAsync(dto.ClientType entityToInsert);
        Task<int?> UpdateAsync(dto.ClientType entityToUpdate);
        Task<int> DeleteAsync(int id);


    }
}
