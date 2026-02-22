using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Interfaces
{
    public interface ISecurityCodeService : IServiceBase
    {

        Task<int?> GenerateSecurityCode(int totalCodeToGenerate, int securityCodeTypeId = 12);
        Task<bool> ValidateSecurityCode(string securityCode);
        Task<int> MarkSecurityCodeUsed(string securityCode, int userId);
        Task<dto.SecurityCode> GetSecurityCodeByCode(string securityCode);
    }
}
