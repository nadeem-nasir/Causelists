using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;

namespace Causelists.Repository
{
    public class ClientDepartmentRepository : RepositoryBase, IClientDepartmentRepository
    {
        public ClientDepartmentRepository(ConnectionString connectionString) : base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.ClientDepartment>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.ClientDepartment>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.ClientDepartment>();
            }
        }

        public async Task<IEnumerable<dto.ClientDepartment>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.ClientDepartment>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.ClientDepartment>> GetWhereAsync(string sql, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.ClientDepartment>(sql, filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.ClientDepartment> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.ClientDepartment>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.ClientDepartment clientDepartment)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(clientDepartment);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(ICollection<dto.ClientDepartment> clientDepartment)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync("INSERT INTO ClientDepartment VALUES(@ClientId,@DepartmentContactPerson , @DepartmentName,@DepartmentEmail,@DepartmentPhone, @DepartmentPhone2,@DepartmentDescription)", clientDepartment);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(ICollection<dto.ClientDepartment> clientDepartment)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync("Update ClientDepartment SET ClientId = @ClientId,DepartmentContactPerson = @DepartmentContactPerson ," +
                        " DepartmentName= @DepartmentName," +
                        "DepartmentEmail = @DepartmentEmail,DepartmentPhone= @DepartmentPhone, DepartmentPhone2=@DepartmentPhone2,DepartmentDescription=@DepartmentDescription" +
                        " WHERE ClientDepartmentId = @ClientDepartmentId", clientDepartment);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int?> UpdateAsync(dto.ClientDepartment clientDepartment)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.UpdateAsync(clientDepartment);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
