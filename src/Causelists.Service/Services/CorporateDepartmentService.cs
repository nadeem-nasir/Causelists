using System;
using System.Collections.Generic;
using System.Text;
using Causelists.Service.Interfaces;
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using System.Linq;
using Causelists.Common;


namespace Causelists.Service.Services
{
    public class CorporateDepartmentService : ServiceBase, ICorporateDepartmentService
    {

        private ICorporateDepartmentRepository _corporateRepository;
        private readonly IClientRepository _clientRepository;


        public CorporateDepartmentService(ICorporateDepartmentRepository corporateRepository, IClientRepository clientRepository)
        {
            this._corporateRepository = corporateRepository;
            this._clientRepository = clientRepository;
        }
       

       
        public async Task<dto.CorporateDepartment> GetByIdAsync(int id)
        {
            return await _corporateRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.CorporateDepartment>> GetAllAsync( )
        {
            return await _corporateRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.CorporateDepartment>> GetAllDepartmentBYClientUserIdAsync(int clientIdentityUserId)
        {
            return await _corporateRepository.GetAllDepartmentBYClientUserIdAsync(clientIdentityUserId);
        }
        public async Task<IEnumerable<dto.CorporateDepartment>> GetOnlyDepartmentBYClientUserIdAsync(int clientIdentityUserId)
        {
            return await _corporateRepository.GetOnlyDepartmentBYClientUserIdAsync(clientIdentityUserId);
        }

        public async Task<IEnumerable<dto.CorporateDepartment>> GetWhereAsync(object filters)
        {
            try
            {
                return await _corporateRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.CorporateDepartment department)
        {
            try {
                return await this._corporateRepository.UpdateAsync(department);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.CorporateDepartment>> MergeAsync(dto.CorporateDepartment department)
        {
            try
            {
                var result =  await this._corporateRepository.MergeAsync(department);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.CorporateDepartment>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.CorporateDepartment>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.CorporateDepartment>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }



        public async Task<int?> InsertAsync(dto.CorporateDepartment department)
        {
            try {
                return await this._corporateRepository.InsertAsync(department);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
