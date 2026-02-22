using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface ICaseStatusService : IServiceBase
    {
       Task<IEnumerable<dto.CaseStatus>> GetCaseStatusAllAsync();
        Task<dto.CaseStatus> GetByIdAsync(int id);
    }
}
