using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;
using System.Linq;
using CouponCode;
using Causelists.Common;

namespace Causelists.Service.Services
{
    public class SecurityCodeService : ServiceBase, ISecurityCodeService
    {
        private readonly ISecurityCodeRepository securityCodeServiceRepository;

        private Options opts = new Options();

        public SecurityCodeService(ISecurityCodeRepository securityCodeServiceRepository)
        {
            this.securityCodeServiceRepository = securityCodeServiceRepository;

            opts.Parts = 3;
            opts.PartLength = 3;
            opts.Plaintext = "CauselistsCauselistsCauselists";
        }
        public async Task<int?> GenerateSecurityCode(int totalCodeToGenerate, int securityCodeTypeId = 12)
        {
            try
            {
                var ccb = new CouponCodeBuilder();
                List<dto.SecurityCode> codeList = new List<dto.SecurityCode>();
                for (int i = 0; i < totalCodeToGenerate; i++)
                {
                    codeList.Add(new dto.SecurityCode
                    {
                        SecurityCodeValue = ccb.Generate(opts).ToUpper(),
                        CodeStatusId = 1,
                        CreationDateTime = System.DateTime.UtcNow,
                        UsedDateTime = null,
                        UsedUserId = null,
                        SecurityCodeType = ConvertEnumIdToString(securityCodeTypeId)
                    });
                }                        
               return await securityCodeServiceRepository.InsertAsync(codeList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<bool> ValidateSecurityCode(string securityCode)
        {
            var retVal = string.Empty;
            if (securityCode.Length == 9)
            {
                securityCode = securityCode.Insert(3, "-");
                securityCode = securityCode.Insert(7, "-");
            }
            securityCode = securityCode.ToUpper();
            var result = await securityCodeServiceRepository.GetWhereAsync(" WHERE SecurityCodeValue = @SecurityCodeValue  AND UsedDateTime IS NULL AND UsedUserId IS NULL " , new{ SecurityCodeValue = securityCode });
            if (result.Count() > 0)
            {
                var ccb = new CouponCodeBuilder();
                retVal = ccb.Validate(result.FirstOrDefault().SecurityCodeValue, opts);
            }
            return string.IsNullOrEmpty(retVal) ? false : true;
        }

        public async Task<int> MarkSecurityCodeUsed(string securityCode, int userId)
        {
            return await securityCodeServiceRepository.MarkSecurityCodeUsed(securityCode, userId);
        }


        public async Task<dto.SecurityCode> GetSecurityCodeByCode(string securityCode)
        {
            var result = await securityCodeServiceRepository.GetWhereAsync(" WHERE SecurityCodeValue = @SecurityCodeValue  AND UsedDateTime IS NULL AND UsedUserId IS NULL ", new { SecurityCodeValue = securityCode });
            return result.FirstOrDefault();
        }


        public string ConvertEnumIdToString(int securityCodeTypeId)
        {
        
           var val =  (SecurityCodeTypes)securityCodeTypeId;
            return val.ToString();
        }
    }
}

