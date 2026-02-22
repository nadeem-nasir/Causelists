using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Causelists.Common.Interfaces;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Services
{
   public  class UserDeviceService : ServiceBase, IUserDeviceService
    {
        private readonly IUserDeviceRepository _userDeviceRepository;
        public UserDeviceService(IUserDeviceRepository userDeviceRepository)
        {
            this._userDeviceRepository = userDeviceRepository;

        }

        public async Task<dto.RepositoryActionResult<dto.UserDevice>> DeleteAsync(int id)
        {
            try
            {
                var city = await _userDeviceRepository.GetByIdAsync(id);
                if (city != null)
                {
                    await _userDeviceRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.UserDevice>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.UserDevice>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.UserDevice>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.UserDevice> GetByIdAsync(int id)
        {
            return await _userDeviceRepository.GetByIdAsync(id);

        }
        public async Task<IEnumerable<dto.UserDevice>> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _userDeviceRepository.GetWhereAsync("WHERE UserPhoneNumber = @UserPhoneNumber", new { UserPhoneNumber = phoneNumber });
        }

        public async Task<IEnumerable<dto.UserDevice>> GetByIdentityUserIdAsync(int identityUserId)
        {
            return await _userDeviceRepository.GetWhereAsync("WHERE IdentityUserId = @IdentityUserId", new { IdentityUserId = identityUserId });
        }

        public async Task<IEnumerable<dto.UserDevice>> GetByUserTypesIdAsync(int userTypesId)
        {
            return await _userDeviceRepository.GetWhereAsync("WHERE UserTypesId = @UserTypesId ", new { UserTypesId = userTypesId });
        }

        public async Task<IEnumerable<dto.UserDevice>> GetByUserIdAsync(int userId)
        {
            return await _userDeviceRepository.GetWhereAsync("WHERE UserId = @UserId ", new { UserId = userId });
        }

        public async Task<IEnumerable<dto.UserDevice>> GetByUserDeviceTypeIdAsync(int userDeviceTypeId)
        {
            return await _userDeviceRepository.GetWhereAsync("WHERE UserDeviceTypeId = @UserDeviceTypeId ", new { UserDeviceTypeId = userDeviceTypeId });
        }

        public async Task<IEnumerable<dto.UserDevice>> GetByUserDeviceRegistrationId(string UserDeviceRegistrationId)
        {
            return await _userDeviceRepository.GetWhereAsync("WHERE UserDeviceRegistrationId = @UserDeviceRegistrationId ", new { UserDeviceRegistrationId = UserDeviceRegistrationId });

        }
        public async Task<IEnumerable<dto.UserDevice>> GetUserDeviceAllAsync()
        {
            return await _userDeviceRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.UserDevice>> GetWhereAsync(object filters)
        {
            try
            {
                return await _userDeviceRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertUserDeviceAsync(dto.UserDevice userDevice)
        {
            try
            {

                return await _userDeviceRepository.InsertAsync(userDevice);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public async Task<dto.RepositoryActionResult<dto.UserDevice>> UpdateUserDeviceAsync(dto.UserDevice userDevice)
        {
            try
            {
                var result = await _userDeviceRepository.UpdateAsync(userDevice);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.UserDevice>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.UserDevice>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.UserDevice>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.UserDevice>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _userDeviceRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}
