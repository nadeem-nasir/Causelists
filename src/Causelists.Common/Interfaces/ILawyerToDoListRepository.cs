using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface ILawyerToDoListRepository
    {
        Task<dto.LawyerToDoList> GetByIdAsync(int id);
        Task<IEnumerable<dto.LawyerToDoList>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.LawyerToDoList>> GetAllAsync();
        Task<int?> InsertAsync(dto.LawyerToDoList entityToInsert);
        Task<int?> UpdateAsync(dto.LawyerToDoList entityToUpdate);
        Task<int> DeleteAsync(int id);
    }
}
