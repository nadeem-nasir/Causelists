using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface IIdentityUserTokensService : IServiceBase
    {
        Task<dto.IdentityUserTokens> GetUserTokensByIdAsync(int id);

        Task<IEnumerable<dto.IdentityUserTokens>> GetUserTokensWhereAsync(object filters);
        Task<IEnumerable<dto.IdentityUserTokens>> GetToken(string refreshToken);
        Task<IEnumerable<dto.IdentityUserTokens>> GetUserTokensAllAsync();

        Task<bool> InsertUserTokensAsync(dto.IdentityUserTokens token);

        Task<int?> UpdateUserTokensAsync(dto.IdentityUserTokens token);

        Task<dto.RepositoryActionResult<dto.IdentityUserTokens>> DeleteUserTokensAsync(int id);

        bool ExpireToken(dto.IdentityUserTokens token);
    }
}
