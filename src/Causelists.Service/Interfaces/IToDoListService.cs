using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Service.Interfaces
{
    public interface IToDoListService : IServiceBase
    {
        Task<dto.ToDoList> GetByIdAsync(int id);
        Task<IEnumerable<dto.ToDoList>> GetToDoListAllAsync();
        Task<dto.RepositoryActionResult<dto.ToDoList>> DeleteAsync(int id);
        Task<IEnumerable<dto.ToDoList>> GetWhereAsync(object filters);
        Task<int?> InsertToDoListAsync(dto.ToDoList ToDoList);
        //Task<int?> UpdateToDoListAsync(dto.ToDoList ToDoList);
        Task<dto.RepositoryActionResult<dto.ToDoList>> UpdateToDoListAsync(dto.ToDoList ToDoList);
        Task<IEnumerable<dto.ToDoList>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);
        //Task<dto.ToDoList> GetToDoListByIdentityUserId(int identityUserId);
        Task<IEnumerable<dto.ToDoList>> GetToDoListByLawyerId(int lawyerId);
    }
}
