
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;


namespace Causelists.Service.Services
{
    public class LegalFormService : ServiceBase, ILegalFormService
    {
        private readonly ILegalFormRepository _legalFormRepository;
        #region const
        public LegalFormService(ILegalFormRepository legalFormRepository)
        {
            _legalFormRepository = legalFormRepository;

        }

        #endregion

        #region methods 
        public async Task<int?> InsertLawyerAsync(dto.LegalForm legalForm)
        {
            try
            {
                return await _legalFormRepository.InsertAsync(legalForm);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.legalFormShort>> GetAllLegalFormShortAsync()
        {
            return await _legalFormRepository.GetAllLegalFormShortAsync();
        }

        public async Task<dto.LegalForm> GetLegalFormByIdAsync(int legalFormId)
        {
            return await _legalFormRepository.GetByIdAsync(legalFormId);
        }

        #endregion
    }
}
