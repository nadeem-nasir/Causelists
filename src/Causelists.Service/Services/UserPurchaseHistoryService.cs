using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Causelists.Common.Interfaces;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Services
{
    public class UserPurchaseHistoryService : ServiceBase, IUserPurchaseHistoryService
    {
        private readonly IUserPurchaseHistoryRepository _userPurchaseHistoryRepository;
        public UserPurchaseHistoryService(IUserPurchaseHistoryRepository userPurchaseHistoryRepository)
        {
            _userPurchaseHistoryRepository = userPurchaseHistoryRepository;
        }

        public async Task<dto.RepositoryActionResult<dto.UserPurchaseHistory>> DeleteAsync(int id)
        {
            try
            {
                var UserPurchaseHistory = await _userPurchaseHistoryRepository.GetByIdAsync(id);
                if (UserPurchaseHistory != null)
                {
                    await _userPurchaseHistoryRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.UserPurchaseHistory>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.UserPurchaseHistory>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.UserPurchaseHistory>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.UserPurchaseHistory> GetByIdAsync(int id)
        {
            return await _userPurchaseHistoryRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.UserPurchaseHistory>> GetUserPurchaseHistoryAllAsync()
        {
            return await _userPurchaseHistoryRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.UserPurchaseHistory>> GetWhereAsync(object filters)
        {
            try
            {
                return await _userPurchaseHistoryRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.UserPurchaseHistory>> GetWhereAsync(string query, object filters)
        {
            try
            {
                return await _userPurchaseHistoryRepository.GetWhereAsync(query, filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<int?> InsertUserPurchaseHistoryAsync(dto.UserPurchaseHistory UserPurchaseHistory)
        {
            try
            {

                return await _userPurchaseHistoryRepository.InsertAsync(UserPurchaseHistory);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.UserPurchaseHistory>> UpdateUserPurchaseHistoryAsync(dto.UserPurchaseHistory UserPurchaseHistory)
        {
            try
            {
                var result = await _userPurchaseHistoryRepository.UpdateAsync(UserPurchaseHistory);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.UserPurchaseHistory>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.UserPurchaseHistory>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.UserPurchaseHistory>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.UserPurchaseHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _userPurchaseHistoryRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
