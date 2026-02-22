using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
   public interface ICodeStatusRepository
    {
        Task<dto.CodeStatus> GetByIdAsync(int id);
        Task<IEnumerable<dto.CodeStatus>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.CodeStatus>> GetAllAsync();
        Task<int?> InsertAsync(dto.CodeStatus codeStatus);
        Task<int?> UpdateAsync(dto.CodeStatus codeStatus);
        Task<int> DeleteAsync(int id);
    }
}
