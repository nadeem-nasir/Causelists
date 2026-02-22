using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
   public  interface ILawyerClientRepository
    {
        Task<dto.LawyerClient> GetByIdAsync(int id);
        Task<IEnumerable<dto.LawyerClient>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.LawyerClient>> GetAllAsync();
        Task<int?> InsertAsync(dto.LawyerClient entityToInsert);
        Task<int?> UpdateAsync(dto.LawyerClient entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
