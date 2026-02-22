using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface INewsRepository
    {
        Task<dto.News> GetByIdAsync(int id);
        Task<IEnumerable<dto.News>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.News>> GetAllAsync();
        Task<int?> InsertAsync(dto.News entityToInsert);
        Task<int?> UpdateAsync(dto.News entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.News>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string  orderBy, object parameters = null);
        
        // Task<dto.News> GetByIdAsync(int id);
        //Task<List<News>> GetAsync(Expression<Func<News, bool>> predicate);
        //Task<List<News>> GetAllAsync();
        //Task InsertAsync(News person);
        //Task UpdateAsync(News person);
        //Task DeleteAsync(int id);

    }
}
