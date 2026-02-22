using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Common.Interfaces
{
    public interface IToDoListRepository
    {
        Task<dto.ToDoList> GetByIdAsync(int id);
        Task<IEnumerable<dto.ToDoList>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.ToDoList>> GetAllAsync();
        Task<int?> InsertAsync(dto.ToDoList entityToInsert);
        Task<int?> UpdateAsync(dto.ToDoList entityToUpdate);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<dto.ToDoList>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        Task<IEnumerable<dto.ToDoList>> GetToDoListByLawyerId(int lawyerId);
    }
}
