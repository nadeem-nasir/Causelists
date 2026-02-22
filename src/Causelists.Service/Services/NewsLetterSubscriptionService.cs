using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Service.Interfaces;
using Causelists.Common.Interfaces;
namespace Causelists.Service.Services
{
    public class NewsLetterSubscriptionService : ServiceBase, INewsLetterSubscriptionService
    {
        private readonly INewsLetterSubscription _newsLetterSubscription;
        public NewsLetterSubscriptionService(INewsLetterSubscription newsLetterSubscription)
        {
            _newsLetterSubscription = newsLetterSubscription;
        }

        public  async Task<dto.RepositoryActionResult<dto.NewsLetterSubscription>> DeleteNewsLetterAsync(int id)
        {
            try
            {
                var newsLetter = await _newsLetterSubscription.GetByIdAsync(id);
                if (newsLetter != null)
                {
                    await _newsLetterSubscription.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.NewsLetterSubscription>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.NewsLetterSubscription>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.NewsLetterSubscription>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.NewsLetterSubscription>> GetNewsLetterAllAsync()
        {
            return await _newsLetterSubscription.GetAllAsync();
        }

        public async Task<dto.NewsLetterSubscription> GetNewsLetterByIdAsync(int id)
        {
            return await _newsLetterSubscription.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.NewsLetterSubscription>> GetNewsLetterWhereAsync(object filters)
        {
            try
            {
                return await _newsLetterSubscription.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertNewsLetterAsync(dto.NewsLetterSubscription newsLetter)
        {
            try
            {
                return await _newsLetterSubscription.InsertAsync(newsLetter);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateNewsLetterAsync(dto.NewsLetterSubscription newsLetter)
        {
            try
            {
                return await _newsLetterSubscription.UpdateAsync(newsLetter);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
