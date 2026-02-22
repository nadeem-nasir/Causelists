using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface IPhoneService : IServiceBase
    {
        Task<dto.Phone> GetPhoneByIdAsync(int id);

        Task<IEnumerable<dto.Phone>> GetPhoneWhereAsync(object filters);

        Task<IEnumerable<dto.Phone>> GetPhoneAllAsync();

        Task<int?> InsertPhoneAsync(dto.Phone organization);

        Task<int?> UpdatePhoneAsync(dto.Phone organization);

        Task<dto.RepositoryActionResult<dto.Phone>> DeletePhoneAsync(int id);
    }
}
