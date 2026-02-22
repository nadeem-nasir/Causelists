using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class IdentityUserTokensService : IIdentityUserTokensService
    {
        private readonly IIdentityUserTokensRepository _identityUserTokensRepository;
        #region const
        public IdentityUserTokensService(IIdentityUserTokensRepository identityUserTokensRepository)
        {
            _identityUserTokensRepository = identityUserTokensRepository;
        }
        #endregion
        public async Task<dto.RepositoryActionResult<dto.IdentityUserTokens>> DeleteUserTokensAsync(int id)
        {
            try
            {
                var token = await _identityUserTokensRepository.GetByIdAsync(id);
                if (token != null)
                {
                    await _identityUserTokensRepository.DeleteAsync(id);
                    new dto.RepositoryActionResult<dto.IdentityUserTokens>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.IdentityUserTokens>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.IdentityUserTokens>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public bool ExpireToken(dto.IdentityUserTokens token)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<dto.IdentityUserTokens>> GetUserTokensAllAsync()
        {
            return await _identityUserTokensRepository.GetAllAsync();
        }

        public async Task<dto.IdentityUserTokens> GetUserTokensByIdAsync(int id)
        {
            return await _identityUserTokensRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.IdentityUserTokens>> GetUserTokensWhereAsync(object filters)
        {
            try
            {
                return await _identityUserTokensRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.IdentityUserTokens>> GetToken(string refreshToken)
        {
            try
            {
                return await _identityUserTokensRepository.GetWhereAsync(" WHERE  Value = @Value", new { Value = refreshToken } );
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> InsertUserTokensAsync(dto.IdentityUserTokens token)
        {
            try
            {
                 var result =  await _identityUserTokensRepository.InsertAsync(token);
                if(result.HasValue && result.Value>0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateUserTokensAsync(dto.IdentityUserTokens token)
        {
            try
            {
                return await _identityUserTokensRepository.UpdateAsync(token);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
