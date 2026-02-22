using System;
using System.Collections.Generic;
using System.Text;
using Causelists.Service.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.Interfaces;

namespace Causelists.Service.Services
{
    public class CorporateDepartmentContactService : ServiceBase, ICorporateDepartmentContactService
    {
        private ICorporateDepartmentContactRepository _corporateContactRepository;
        public CorporateDepartmentContactService(ICorporateDepartmentContactRepository corporateContactRepository)
        {
            this._corporateContactRepository = corporateContactRepository;
        }

        public async Task<int?> InsertAsync(List<dto.CorporateDepartmentContact> contact)
        {
            try
            {
                return await this._corporateContactRepository.InsertAsync(contact);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(dto.CorporateDepartmentContact contactList)
        {
            try
            {
                return await this._corporateContactRepository.InsertAsync(contactList);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(object filters)
        {
            try
            {
                return await this._corporateContactRepository.GetWhereAsync(filters);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(int departmentId)
        {
            try
            {
                return await this._corporateContactRepository.GetWhereAsync("SELECT * FROM CorporateDepartmentContact Where CorporateDepartmentId =@CorporateDepartmentId", new { CorporateDepartmentId = departmentId });
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<dto.CorporateDepartmentContact> GetByIdAsync(int id)
        {
            try
            {
                return await this._corporateContactRepository.GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<int?> UpdateAsync(List<dto.CorporateDepartmentContact> contacts)
        {
            try
            {
                return await this._corporateContactRepository.UpdateAsync(contacts);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<int?> UpdateAsync(dto.CorporateDepartmentContact entityToUpdate)
        {
            try
            {
                return await this._corporateContactRepository.UpdateAsync(entityToUpdate);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
