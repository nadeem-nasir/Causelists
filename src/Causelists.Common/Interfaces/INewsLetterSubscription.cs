using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
    public interface INewsLetterSubscription
    {
        Task<dto.NewsLetterSubscription> GetByIdAsync(int id);
        Task<IEnumerable<dto.NewsLetterSubscription>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.NewsLetterSubscription>> GetAllAsync();
        Task<int?> InsertAsync(dto.NewsLetterSubscription entityToInsert);
        Task<int?> UpdateAsync(dto.NewsLetterSubscription entityToUpdate);
        Task<int> DeleteAsync(int id);

    }
}
