
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;
namespace Causelists.Service.Services
{
    public class PictureService : ServiceBase, IPictureService
    {
        private IPictureRepository _pictureRepository;

        public PictureService(IPictureRepository pictureRepository)
        {
            this._pictureRepository= pictureRepository;
        }

        public async Task<dto.RepositoryActionResult<dto.Picture>> DeleteAsync(int id)
        {
            try
            {
                var Picture = await _pictureRepository.GetByIdAsync(id);
                if (Picture != null)
                {
                    await _pictureRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.Picture>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Picture>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Picture>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.Picture> GetByIdAsync(int id)
        {
            return await _pictureRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.Picture>> GetPictureAllAsync()
        {
            return await _pictureRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.Picture>> GetWhereAsync(object filters)
        {
            try
            {
                return await _pictureRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertPictureAsync(dto.Picture Picture)
        {
            try
            {
                return await _pictureRepository.InsertAsync(Picture);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<dto.RepositoryActionResult<dto.Picture>> UpdatePictureAsync(dto.Picture Picture)
        {
            try
            {
                var result = await _pictureRepository.UpdateAsync(Picture);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Picture>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.Picture>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Picture>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        //public async Task<IEnumerable<dto.Picture>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        //{
        //    try
        //    {
        //        return await _pictureRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        //public async Task<IEnumerable<dto.Picture>> GetListPagedAsync(int caseId, int pageNumber, int pageSize)
        //{
        //    try
        //    {
        //        return await _pictureRepository.GetListPagedAsync(caseId, pageNumber, pageSize);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
}
