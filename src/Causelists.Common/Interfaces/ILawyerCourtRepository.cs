using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ILawyerCourtRepository
    {
        Task<dto.LawyerCourt> GetByIdAsync(int id);
        Task<IEnumerable<dto.LawyerCourt>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.LawyerCourt>> GetAllAsync();
        Task<int?> InsertAsync(dto.LawyerCourt entityToInsert);
        Task<int?> UpdateAsync(dto.LawyerCourt entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
