using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Service.Interfaces
{
    public interface INewsLetterSubscriptionService : IServiceBase
    {
        Task<dto.NewsLetterSubscription> GetNewsLetterByIdAsync(int id);

        Task<IEnumerable<dto.NewsLetterSubscription>> GetNewsLetterWhereAsync(object filters);

        Task<IEnumerable<dto.NewsLetterSubscription>> GetNewsLetterAllAsync();

        Task<int?> InsertNewsLetterAsync(dto.NewsLetterSubscription newsLetter);

        Task<int?> UpdateNewsLetterAsync(dto.NewsLetterSubscription newsLetter);

        Task<dto.RepositoryActionResult<dto.NewsLetterSubscription>> DeleteNewsLetterAsync(int id);
    }
}
