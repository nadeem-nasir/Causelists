using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
   public  class AddressService :ServiceBase, IAddressService
    {
        private readonly IAddressRepository addressRepository;
        #region const
        public AddressService(IAddressRepository addressRepository)
        {
            this.addressRepository = addressRepository;
        }
        #endregion

        public async Task<dto.RepositoryActionResult<dto.Address>> DeleteAddressAsync(int id)
        {
            try
            {
                var address = await addressRepository.GetByIdAsync(id);
                if (address != null)
                {
                    await addressRepository.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.Address>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Address>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Address>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Address>> GetAddressAllAsync()
        {
            return await addressRepository.GetAllAsync();
        }

        public async Task<dto.Address> GetAddressByIdAsync(int id)
        {
            return await addressRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Address>> GetAddressWhereAsync(object filters)
        {
            try
            {
                return await addressRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAddressAsync(dto.Address address)
        {
            try
            {
                return await addressRepository.InsertAsync(address);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAddressAsync(dto.Address address)
        {
            try
            {
                return await addressRepository.UpdateAsync(address);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
