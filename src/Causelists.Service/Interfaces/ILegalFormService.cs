using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
namespace Causelists.Service.Interfaces
{
    public interface ILegalFormService : IServiceBase
    {
        Task<int?> InsertLawyerAsync(dto.LegalForm legalForm);
        Task<IEnumerable<dto.legalFormShort>> GetAllLegalFormShortAsync();
        Task<dto.LegalForm> GetLegalFormByIdAsync(int legalFormId);
    }
}
