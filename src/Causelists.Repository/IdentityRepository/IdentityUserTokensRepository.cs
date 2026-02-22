using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public class IdentityUserTokensRepository: RepositoryBase,IIdentityUserTokensRepository
    {
        public IdentityUserTokensRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.IdentityUserTokens>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ExpireToken(dto.IdentityUserTokens token)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<dto.IdentityUserTokens>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetListAsync<dto.IdentityUserTokens>();
            }
        }

        public async Task<dto.IdentityUserTokens> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.IdentityUserTokens>(id);
            }
        }

        public async  Task<IEnumerable<dto.IdentityUserTokens>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.IdentityUserTokens>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(dto.IdentityUserTokens entityToInsert)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(entityToInsert);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async  Task<int?> UpdateAsync(dto.IdentityUserTokens entityToUpdate)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.UpdateAsync(entityToUpdate);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.IdentityUserTokens>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.IdentityUserTokens>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
