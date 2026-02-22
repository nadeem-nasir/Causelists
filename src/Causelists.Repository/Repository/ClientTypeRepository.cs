using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public class ClientTypeRepository: RepositoryBase, IClientTypeRepository
    {
        public ClientTypeRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.ClientType>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.ClientType>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.ClientType>();
            }
        }

        public async Task<IEnumerable<dto.ClientType>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.ClientType>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.ClientType> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.ClientType>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.ClientType organization)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(organization);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.ClientType organization)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    return await connection.UpdateAsync(organization);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
