using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Service.Interfaces
{
   public interface INewsService:IServiceBase
    {
       Task<dto.News>  GetByIdAsync(int id);
       Task<IEnumerable<dto.News>> GetNewsAllAsync();
        Task<dto.RepositoryActionResult<dto.News>> DeleteAsync(int id);
        Task<IEnumerable<dto.News>> GetWhereAsync(object filters);
        Task<int?> InsertNewsAsync(dto.News news);
        Task<int?> UpdateNewsAsync(dto.News news);
        Task<IEnumerable<dto.News>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
    }
}
