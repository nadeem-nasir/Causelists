using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Causelists.Common.Interfaces;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;

namespace Causelists.Service.Services
{
    public class OrganizationLawyerService : ServiceBase, IOrganizationLawyerService
    {
        private readonly IOrganizationLawyerRepository _organizationLawyerRepository;
        public OrganizationLawyerService(IOrganizationLawyerRepository organizationLawyerRepository)
        {
            _organizationLawyerRepository = organizationLawyerRepository;

        }
        public async Task<dto.RepositoryActionResult<dto.OrganizationLawyer>> DeleteAsync(int id)
        {
            try
            {
                var OrganizationLawyer = await _organizationLawyerRepository.GetByIdAsync(id);
                if (OrganizationLawyer != null)
                {
                    await _organizationLawyerRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.OrganizationLawyer>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.OrganizationLawyer>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.OrganizationLawyer>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.OrganizationLawyer> GetByIdAsync(int id)
        {
            return await _organizationLawyerRepository.GetByIdAsync(id);

        }

        public async Task<IEnumerable<dto.OrganizationLawyer>> GetOrganizationLawyerAllAsync()
        {
            return await _organizationLawyerRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.OrganizationLawyer>> GetWhereAsync(object filters)
        {
            try
            {
                return await _organizationLawyerRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertOrganizationLawyerAsync(dto.OrganizationLawyer OrganizationLawyer)
        {
            try
            {

                return await _organizationLawyerRepository.InsertAsync(OrganizationLawyer);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.OrganizationLawyer>> UpdateOrganizationLawyerAsync(dto.OrganizationLawyer OrganizationLawyer)
        {
            try
            {
                var result = await _organizationLawyerRepository.UpdateAsync(OrganizationLawyer);
                if (result.HasValue && result.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.OrganizationLawyer>(null, dto.RepositoryActionStatus.Updated);
                }
                return new dto.RepositoryActionResult<dto.OrganizationLawyer>(null, dto.RepositoryActionStatus.Error);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.OrganizationLawyer>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        //public async Task<IEnumerable<dto.OrganizationLawyer>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        //{
        //    try
        //    {
        //        return await _organizationLawyerRepository.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}
    }
}
