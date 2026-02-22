using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Text;

namespace Causelists.Service.Interfaces
{
    public interface ICityService : IServiceBase
    {
        Task<dto.City> GetByIdAsync(int id);
        Task<IEnumerable<dto.City>> GetCityAllAsync();
        Task<dto.RepositoryActionResult<dto.City>> DeleteAsync(int id);
        Task<IEnumerable<dto.City>> GetWhereAsync(object filters);
        Task<int?> InsertCityAsync(dto.City city);
        //Task<int?> UpdateCityAsync(dto.City city);
        Task<dto.RepositoryActionResult<dto.City>> UpdateCityAsync(dto.City city);
        Task<IEnumerable<dto.City>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
    
    }
}
