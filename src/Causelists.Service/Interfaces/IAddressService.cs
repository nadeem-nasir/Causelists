using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
   public interface  IAddressService : IServiceBase
    {
        Task<dto.Address> GetAddressByIdAsync(int id);

        Task<IEnumerable<dto.Address>> GetAddressWhereAsync(object filters);

        Task<IEnumerable<dto.Address>> GetAddressAllAsync();

        Task<int?> InsertAddressAsync(dto.Address address);

        Task<int?> UpdateAddressAsync(dto.Address address);

        Task<dto.RepositoryActionResult<dto.Address>> DeleteAddressAsync(int id);
    }
}
