using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ISecurityCodeRepository
    {
        Task<dto.SecurityCode> GetByIdAsync(int id);
        Task<IEnumerable<dto.SecurityCode>> GetWhereAsync(string query, object filters);
        Task<IEnumerable<dto.SecurityCode>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.SecurityCode>> GetAllAsync();
        Task<int?> InsertAsync(dto.SecurityCode securityCode);
        Task<int> InsertAsync(List<dto.SecurityCode> securityCode);
        Task<int?> UpdateAsync(dto.SecurityCode securityCode);
        Task<int> MarkSecurityCodeUsed(string securityCode, int userId);
        Task<int> DeleteAsync(int id);

    }
}
