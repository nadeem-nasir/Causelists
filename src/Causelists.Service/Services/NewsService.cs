using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
   public class NewsService: ServiceBase , INewsService
    {
        private readonly INewsRepository _newsRepository;
        public NewsService(INewsRepository newsRepository)
        {
            _newsRepository = newsRepository;
        }

        public async Task<dto.RepositoryActionResult<dto.News>> DeleteAsync(int id)
        {
            try
            {
                var news = await _newsRepository.GetByIdAsync(id);
                if (news != null)
                {
                    await _newsRepository.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.Organization>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.News>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.News>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.News> GetByIdAsync(int id)
        {
            return  await _newsRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.News>> GetNewsAllAsync()
        {
            return await _newsRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.News>> GetWhereAsync(object filters)
        {
            try
            {
                return await _newsRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertNewsAsync(dto.News news)
        {
            try
            {
                news.NewsCreatedOnUtc = System.DateTime.UtcNow;
                return await _newsRepository.InsertAsync(news);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateNewsAsync(dto.News news)
        {
            try
            {
                return await _newsRepository.UpdateAsync(news);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.News>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {           
                    return await _newsRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);          
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
