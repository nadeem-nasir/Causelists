using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Causelists.Common.Interfaces;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
namespace Causelists.Service.Services
{
    public  class CityService : ServiceBase,ICityService
    {
        private readonly ICityRepository _cityRepository;
        public CityService(ICityRepository cityRepository)
        {
            _cityRepository = cityRepository;
        }

        public async Task<dto.RepositoryActionResult<dto.City>> DeleteAsync(int id)
        {
            try
            {
                var city = await _cityRepository.GetByIdAsync(id);
                if (city != null)
                {
                    await _cityRepository.DeleteAsync(id);
                   return  new dto.RepositoryActionResult<dto.City>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.City>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.City>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.City> GetByIdAsync(int id)
        {
            return await _cityRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.City>> GetCityAllAsync()
        {
            return await _cityRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.City>> GetWhereAsync(object filters)
        {
            try
            {
                return await _cityRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int?> InsertCityAsync(dto.City city)
        {
            try
            {              
                return await _cityRepository.InsertAsync(city);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.City>> UpdateCityAsync(dto.City city)
        {
            try
            {
               var result = await _cityRepository.UpdateAsync(city);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.City>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.City>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.City>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.City>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _cityRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
