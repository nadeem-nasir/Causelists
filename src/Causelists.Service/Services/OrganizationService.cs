using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using Causelists.Service.Interfaces;
using System.Collections.Generic;
using System;

namespace Causelists.Service.Services
{
    public class OrganizationService : ServiceBase, IOrganizationService
    {
        private readonly IOrganizationRepository organizationRepository;

        public OrganizationService(IOrganizationRepository organizationRepository)
        {
            this.organizationRepository = organizationRepository;

        }
        public async Task<dto.RepositoryActionResult<dto.Organization>> DeleteAsync(int id)
        {
            try
            {
                var org = await organizationRepository.GetByIdAsync(id);
                if(org!= null)
                {
                    await organizationRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.Organization>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Organization>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Organization>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Organization>> GetAllAsync()
        {
            return await organizationRepository.GetAllAsync();
        }

        public async Task<dto.Organization> GetByIdAsync(int id)
        {
            return await organizationRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Organization>> GetWhereAsync(object filters)
        {
            try
            {
                return await organizationRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(dto.Organization organization)
        {
            try
            {
                return await organizationRepository.InsertAsync(organization);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.Organization organization)
        {
            try
            {
                return await organizationRepository.UpdateAsync(organization);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }
}
