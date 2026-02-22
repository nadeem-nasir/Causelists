using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class PhoneService : ServiceBase, IPhoneService
    {
        private readonly IPhoneRepository phoneRepository;
        #region const
        public PhoneService(IPhoneRepository phoneRepository)
        {
            this.phoneRepository = phoneRepository;
        }
        #endregion

        public async Task<dto.RepositoryActionResult<dto.Phone>> DeletePhoneAsync(int id)
        {
            try
            {
                var phone = await phoneRepository.GetByIdAsync(id);
                if (phone != null)
                {
                    await phoneRepository.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.Phone>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Phone>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Phone>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Phone>> GetPhoneAllAsync()
        {
            return await phoneRepository.GetAllAsync();
        }

        public async Task<dto.Phone> GetPhoneByIdAsync(int id)
        {
            return await phoneRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Phone>> GetPhoneWhereAsync(object filters)
        {
            try
            {
                return await phoneRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertPhoneAsync(dto.Phone phone)
        {
            try
            {
                return await phoneRepository.InsertAsync(phone);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdatePhoneAsync(dto.Phone phone)
        {
            try
            {
                return await phoneRepository.UpdateAsync(phone);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
