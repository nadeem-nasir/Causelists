using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using System.Text;

namespace Causelists.Service.Interfaces
{
    public interface IUserDeviceService : IServiceBase
    {
        Task<dto.UserDevice> GetByIdAsync(int id);
        Task<IEnumerable<dto.UserDevice>> GetUserDeviceAllAsync();
        Task<dto.RepositoryActionResult<dto.UserDevice>> DeleteAsync(int id);
        Task<IEnumerable<dto.UserDevice>> GetWhereAsync(object filters);
        Task<int?> InsertUserDeviceAsync(dto.UserDevice UserDevice);
        Task<dto.RepositoryActionResult<dto.UserDevice>> UpdateUserDeviceAsync(dto.UserDevice UserDevice);
        Task<IEnumerable<dto.UserDevice>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null);

        Task<IEnumerable<dto.UserDevice>> GetByPhoneNumberAsync(string phoneNumber);
        Task<IEnumerable<dto.UserDevice>> GetByIdentityUserIdAsync(int identityUserId);
        Task<IEnumerable<dto.UserDevice>> GetByUserTypesIdAsync(int userTypesId);
        Task<IEnumerable<dto.UserDevice>> GetByUserIdAsync(int userId);
        Task<IEnumerable<dto.UserDevice>> GetByUserDeviceTypeIdAsync(int userDeviceTypeId);
        Task<IEnumerable<dto.UserDevice>> GetByUserDeviceRegistrationId(string UserDeviceRegistrationId);

    }
}
