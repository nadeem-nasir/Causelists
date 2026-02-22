using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class CaseScheduleTypeService : ServiceBase, ICaseScheduleTypeService
    {
        private readonly ICaseScheduleTypeRepository _caseScheduleTypeRepository;
        public CaseScheduleTypeService(ICaseScheduleTypeRepository caseScheduleTypeRepository)
        {
            this._caseScheduleTypeRepository = caseScheduleTypeRepository;

        }


        public async Task<dto.RepositoryActionResult<dto.CaseScheduleType>> DeleteAsync(int id)
        {
            try
            {
                var org = await _caseScheduleTypeRepository.GetByIdAsync(id);
                if (org != null)
                {
                    await _caseScheduleTypeRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.CaseScheduleType>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.CaseScheduleType>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.CaseScheduleType>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.CaseScheduleType>> GetAllAsync()
        {
            return await _caseScheduleTypeRepository.GetAllAsync();
        }

        public async Task<dto.CaseScheduleType> GetByIdAsync(int id)
        {
            return await _caseScheduleTypeRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.CaseScheduleType>> GetWhereAsync(object filters)
        {
            try
            {
                return await _caseScheduleTypeRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(dto.CaseScheduleType caseScheduleType)
        {
            try
            {
                return await _caseScheduleTypeRepository.InsertAsync(caseScheduleType);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.CaseScheduleType caseScheduleType)
        {
            try
            {
                return await _caseScheduleTypeRepository.UpdateAsync(caseScheduleType);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
