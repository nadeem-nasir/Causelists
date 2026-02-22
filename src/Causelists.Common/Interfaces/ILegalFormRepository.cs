using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ILegalFormRepository
    {
        Task<dto.LegalForm> GetByIdAsync(int id);
        Task<IEnumerable<dto.LegalForm>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.LegalForm>> GetAllAsync();
        Task<IEnumerable<dto.legalFormShort>> GetAllLegalFormShortAsync();
        Task<int?> InsertAsync(dto.LegalForm entityToInsert);
        Task<int?> UpdateAsync(dto.LegalForm entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
