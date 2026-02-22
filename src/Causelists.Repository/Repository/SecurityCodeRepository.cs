using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;

namespace Causelists.Repository
{
   public  class SecurityCodeRepository:RepositoryBase, ISecurityCodeRepository
    {
        public SecurityCodeRepository(ConnectionString connectionString):base(connectionString) { }
        
        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.SecurityCode>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.SecurityCode>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.SecurityCode>();
            }
        }

        public async Task<IEnumerable<dto.SecurityCode>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.SecurityCode>(query, filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.SecurityCode>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.SecurityCode>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.SecurityCode> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.SecurityCode>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.SecurityCode securityCode)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(securityCode);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int> InsertAsync(List<dto.SecurityCode> securityCode)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync("INSERT INTO SecurityCode VALUES(@SecurityCodeValue, @CodeStatusId, @CreationDateTime, @UsedDateTime, @UsedUserId, @SecurityCodeType)", securityCode);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.SecurityCode securityCode)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    return await connection.UpdateAsync(securityCode);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
            public async Task<int> MarkSecurityCodeUsed(string securityCode, int userId)
            {
                try
                {
                    using (var connection = MyDapper.CreateConnection(GetConnectionString))
                    {
                        connection.Open();
                        return await connection.ExecuteAsync(" Update SecurityCode SET UsedUserId = @UsedUserId, UsedDateTime = @UsedDateTime  WHERE SecurityCodeValue = @SecurityCodeValue "
                            , new
                            {
                                UsedUserId = userId,
                                UsedDateTime = System.DateTime.UtcNow,
                                SecurityCodeValue = securityCode.ToUpper()
                            });
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    
}
