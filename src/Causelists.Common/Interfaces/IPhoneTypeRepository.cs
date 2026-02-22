using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface IPhoneTypeRepository
    {
        Task<dto.PhoneType> GetByIdAsync(int id);
        Task<IEnumerable<dto.PhoneType>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.PhoneType>> GetAllAsync();
        Task<int?> InsertAsync(dto.PhoneType entityToInsert);
        Task<int?> UpdateAsync(dto.PhoneType entityToUpdate);
        Task<int> DeleteAsync(int id);

    }
}
