using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class EmailService : ServiceBase, IEmailService
    {
        
        private readonly IEmailRepository emailRepository;
        #region const
        public EmailService(IEmailRepository emailRepository)
        {
            this.emailRepository = emailRepository;
        }
        #endregion
        public async Task<dto.RepositoryActionResult<dto.Email>> DeleteEmailAsync(int id)
        {
            try
            {
                var email = await emailRepository.GetByIdAsync(id);
                if (email != null)
                {
                    await emailRepository.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.Email>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Email>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Email>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Email>> GetEmailAllAsync()
        {
            return await emailRepository.GetAllAsync();
        }

        public async Task<dto.Email> GetEmailByIdAsync(int id)
        {
            return await emailRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Email>> GetEmailWhereAsync(object filters)
        {
            try
            {
                return await emailRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertEmailAsync(dto.Email email)
        {
            try
            {
                return await emailRepository.InsertAsync(email);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateEmailAsync(dto.Email email)
        {
            try
            {
                return await emailRepository.UpdateAsync(email);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
