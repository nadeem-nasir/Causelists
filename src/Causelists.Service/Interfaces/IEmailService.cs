using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface IEmailService : IServiceBase
    {

        Task<dto.Email> GetEmailByIdAsync(int id);

        Task<IEnumerable<dto.Email>> GetEmailWhereAsync(object filters);

        Task<IEnumerable<dto.Email>> GetEmailAllAsync();

        Task<int?> InsertEmailAsync(dto.Email email);

        Task<int?> UpdateEmailAsync(dto.Email email);

        Task<dto.RepositoryActionResult<dto.Email>> DeleteEmailAsync(int id);
    }
}
