using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public  class LegalFormRepository: RepositoryBase,  ILegalFormRepository
    {
        public LegalFormRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.LegalForm>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.LegalForm>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.LegalForm>();
            }
        }

        public async Task<IEnumerable<dto.legalFormShort>> GetAllLegalFormShortAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.legalFormShort>();
            }
        }


        public async Task<IEnumerable<dto.LegalForm>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.LegalForm>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.LegalForm> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.LegalForm>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.LegalForm legalForm)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(legalForm);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.LegalForm legalForm)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    return await connection.UpdateAsync(legalForm);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
