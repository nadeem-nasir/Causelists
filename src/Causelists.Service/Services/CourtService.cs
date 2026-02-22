using System;
using System.Collections.Generic;
using System.Text;
using Causelists.Service.Interfaces;
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using System.Linq;
namespace Causelists.Service.Services
{
    public class CourtService : ServiceBase, ICourtService
    {
        private readonly ICourtRepository _courtRepository;
        private readonly ILawyerCourtRepository _lawyerCourtRepository;
        public CourtService(ICourtRepository courtRepository, ILawyerCourtRepository lawyerCourtRepository)
        {
            _courtRepository = courtRepository;
            this._lawyerCourtRepository = lawyerCourtRepository;
        }

        public async Task<dto.RepositoryActionResult<dto.Court>> DeleteAsync(int id)
        {
            try
            {
                var news = await _courtRepository.GetByIdAsync(id);
                if (news != null)
                {
                    await _courtRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.Court>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Court>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Court>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.Court> GetByIdAsync(int id)
        {
            return await _courtRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.Court>> GetCourtsAllAsync(int lawyerId, int page, int pageSize)
        {
            return await _courtRepository.GetAllAsync(lawyerId, page, pageSize);
        }

        public async Task<IEnumerable<dto.Court>> GetWhereAsync(object filters)
        {
            try
            {
                return await _courtRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertCourtAsync(dto.Court court)
        {
            try
            {
                var courtId = await _courtRepository.InsertAsync(court);
                await _lawyerCourtRepository.InsertAsync(new dto.LawyerCourt { CourtId = courtId.Value, LawyerId = court.LawyerId });
                return courtId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.Court>> UpdateCourtAsync(dto.Court court)
        {
            try
            {
                var result = await _courtRepository.UpdateAsync(court);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Court>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.Court>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Court>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Court>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _courtRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region search
        public async Task<IEnumerable<dto.Court>> SearchCourt(string courtName, int lawyerId)
        {
            return await _courtRepository.SearchCourt(courtName, lawyerId);
        }

        public async Task<dto.Court> SearchCourtByName(string courtName, int lawyerId)
        {
            var result = await _courtRepository.SearchCourt(courtName, lawyerId);
            return result.FirstOrDefault();
        }

        #endregion
    }
}
