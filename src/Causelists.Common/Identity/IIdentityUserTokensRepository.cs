using System.Collections.Generic;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;


namespace Causelists.Common.Interfaces
{
   public interface IIdentityUserTokensRepository
    {

        Task<dto.IdentityUserTokens> GetByIdAsync(int id);
        Task<IEnumerable<dto.IdentityUserTokens>> GetWhereAsync(object filters);
        Task<IEnumerable<dto.IdentityUserTokens>> GetAllAsync();
        Task<int?> InsertAsync(dto.IdentityUserTokens entityToInsert);
        Task<int?> UpdateAsync(dto.IdentityUserTokens entityToUpdate);
        Task<int> DeleteAsync(int id);
        bool ExpireToken(dto.IdentityUserTokens token);
        Task<IEnumerable<dto.IdentityUserTokens>> GetWhereAsync(string query, object filters);
        // RToken GetToken(string refresh_token,string client_id);
    }
}
