using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.Interfaces;
using System.Linq;
using Causelists.Service.Interfaces;

namespace Causelists.Service.Services
{
    public class ClerckService : ServiceBase, IClerckService
    {

        private readonly IClerckRepository _clerckRepository;
        private readonly IEmailRepository _emailRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IPhoneRepository _phoneRepository;
       
        #region const
        public ClerckService(IClerckRepository clerckRepository,
            IEmailRepository emailRepository,
            IAddressRepository addressRepository,
            IPhoneRepository phoneRepository)
        {
            this._clerckRepository = clerckRepository;
            this._emailRepository = emailRepository;
            this._addressRepository = addressRepository;
            this._phoneRepository = phoneRepository;

        }
        #endregion

        #region clerck methods
      
        public async Task<dto.RepositoryActionResult<dto.Clerck>> DeleteAsync(int id)
        {
            try
            {
                var clerck = await _clerckRepository.GetByIdAsync(id);
                if (clerck != null)
                {
                    await _clerckRepository.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Clerck>> GetClerckAllAsync()
        {
            return await _clerckRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.Clerck>> GetClerckAllByLawyerIdAsync(int lawyerId)
        {
            try
            {
                return await _clerckRepository.GetWhereAsync("WHERE LawyerId = @LawyerId", new { LawyerId  = lawyerId });
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.Clerck> GetByIdAsync(int id)
        {
            return await _clerckRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Clerck>> GetWhereAsync(object filters)
        {
            try
            {
                return await _clerckRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int?> InsertClerckAsync(dto.Clerck clerck)
        {
            try
            {
                if (clerck.ClerckEmail != null && !string.IsNullOrEmpty(clerck.ClerckEmail.EmailValue))
                {
                    var emailId = await _emailRepository.InsertAsync(clerck.ClerckEmail);
                    clerck.ClerckEmailId = emailId;
                }
                if (clerck.ClerckPhone != null && !string.IsNullOrEmpty(clerck.ClerckPhone.PhoneNumber))
                {
                    var phoneId = await _phoneRepository.InsertAsync(clerck.ClerckPhone);
                    clerck.ClerckPhoneId = phoneId;
                }

                return await _clerckRepository.InsertAsync(clerck);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<dto.RepositoryActionResult<dto.Clerck>> UpdateClerckAsync(dto.Clerck clerck)
        {
            try
            {
                var toUpdate = await _clerckRepository.GetByIdAsync(clerck.ClerckId);
                if(toUpdate== null)
                {
                    return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.NotFound);
                }
                toUpdate.ClerckName = clerck.ClerckName;
                if(clerck.ClerckEmail!= null)
                {
                    if (toUpdate.ClerckEmailId.HasValue && toUpdate.ClerckEmailId > 0)
                    {
                        clerck.ClerckEmail.EmailId = toUpdate.ClerckEmailId.Value;
                        await _emailRepository.UpdateAsync(clerck.ClerckEmail);
                    }
                    else
                    {
                        toUpdate.ClerckEmailId = await _emailRepository.InsertAsync(clerck.ClerckEmail);
                    }
                }
                if(clerck.ClerckPhone != null)
                {
                    if(toUpdate.ClerckPhoneId.HasValue && toUpdate.ClerckPhoneId> 0 )
                    {
                        clerck.ClerckPhone.PhoneId = toUpdate.ClerckPhoneId.Value;
                        await _phoneRepository.UpdateAsync(clerck.ClerckPhone);
                    }
                    else
                    {
                        toUpdate.ClerckPhoneId = await _phoneRepository.InsertAsync(clerck.ClerckPhone);
                    }
                }             
                var result = await _clerckRepository.UpdateAsync(toUpdate);

                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }


        public async Task<dto.RepositoryActionResult<dto.Clerck>> UpdateClerckAsync(dto.ClerckResetInfo clerck)
        {
            try
            {
                var toUpdate = await _clerckRepository.GetByIdAsync(clerck.ClerckId);
                if (toUpdate == null)
                {
                    return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.NotFound);
                }
                toUpdate.ClerckName = clerck.ClerckName;
                if (clerck.ClerckEmail != null)
                {
                    if (toUpdate.ClerckEmailId.HasValue && toUpdate.ClerckEmailId > 0)
                    {
                        clerck.ClerckEmail.EmailId = toUpdate.ClerckEmailId.Value;
                        await _emailRepository.UpdateAsync(clerck.ClerckEmail);
                    }
                    else
                    {
                        toUpdate.ClerckEmailId = await _emailRepository.InsertAsync(clerck.ClerckEmail);
                    }
                }
                if (clerck.ClerckPhone != null)
                {
                    if (toUpdate.ClerckPhoneId.HasValue && toUpdate.ClerckPhoneId > 0)
                    {
                        clerck.ClerckPhone.PhoneId = toUpdate.ClerckPhoneId.Value;
                        await _phoneRepository.UpdateAsync(clerck.ClerckPhone);
                    }
                    else
                    {
                        toUpdate.ClerckPhoneId = await _phoneRepository.InsertAsync(clerck.ClerckPhone);
                    }
                }
                var result = await _clerckRepository.UpdateAsync(toUpdate);

                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Clerck>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }



        public async Task<IEnumerable<dto.Clerck>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                return await _clerckRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<dto.Clerck> GetClerckByIdentityUserId(int identityUserId)
        {
            try
            {
               var clerks =  await _clerckRepository.GetClerck(" WHERE IdentityUserId = @IdentityUserId", new { IdentityUserId = identityUserId });
                return clerks.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       
        #endregion
    }
}
