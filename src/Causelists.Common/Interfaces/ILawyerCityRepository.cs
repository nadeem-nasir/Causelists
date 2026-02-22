using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface ILawyerCityRepository
    {
        Task<dto.LawyerCity> GetByIdAsync(int id);
        Task<IEnumerable<dto.LawyerCity>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.LawyerCity>> GetAllAsync();
        Task<int?> InsertAsync(dto.LawyerCity entityToInsert);
        Task<int?> UpdateAsync(dto.LawyerCity entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<int> UpdatePartialAsync(string sql, object param = null);
        Task<int> DeleteQueryAsync(string sql, object param = null);
        Task<int?> InsertAsync(List<dto.LawyerCity> lawyerCity);
        Task<IEnumerable<dto.LawyerCity>> GetWhereAsync(string query, object filters);
    }
}
