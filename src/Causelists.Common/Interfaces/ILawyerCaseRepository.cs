using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ILawyerCaseRepository
    {
        Task<dto.LawyerCase> GetByIdAsync(int id);
        Task<IEnumerable<dto.LawyerCase>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.LawyerCase>> GetAllAsync();
        Task<int?> InsertAsync(dto.LawyerCase entityToInsert);
        Task<int?> UpdateAsync(dto.LawyerCase entityToUpdate);
        Task<int> DeleteAsync(int id);

    }
}
