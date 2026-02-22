using System;
using System.Collections.Generic;
//using System.Data.SqlClient;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
using System.Transactions;
using System.Data;
using System.Linq;

namespace Causelists.Repository
{
    public class CorporateDepartmentContactRepository : RepositoryBase, ICorporateDepartmentContactRepository
    {
        public CorporateDepartmentContactRepository(ConnectionString connectionString) : base(connectionString) { }


        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.CorporateDepartmentContact>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.CorporateDepartmentContact>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.CorporateDepartmentContact>();
            }
        }



        public async Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.CorporateDepartmentContact>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.CorporateDepartmentContact>> GetWhereAsync(string sql, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.QueryAsync<dto.CorporateDepartmentContact>(sql, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.CorporateDepartmentContact> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.CorporateDepartmentContact>(id);
            }
        }

        public async Task<int?> InsertAsync(List<dto.CorporateDepartmentContact> contactList)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var affectedRows = await connection.ExecuteAsync(" INSERT INTO CorporateDepartmentContact VALUES(@CorporateDepartmentId, @CorporateDepartmentEmail, @CorporateDepartmentPhone)", contactList);
                    return affectedRows;
                }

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
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var affectedRows = await connection.InsertAsync(contactList);
                    return affectedRows;
                }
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
        public async Task<int?> UpdateAsync(List<dto.CorporateDepartmentContact> departmentContacts)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var list = new List<DynamicParameters>();
                    foreach (var dept in departmentContacts)
                    {
                        var p = new DynamicParameters();
                        p.Add("deptid", dept.CorporateDepartmentId);
                        p.Add("contactid", dept.CorporateDepartmentContactId);
                        p.Add("email", dept.CorporateDepartmentEmail);
                        p.Add("phone", dept.CorporateDepartmentPhone);
                        list.Add(p);
                    }


                    return await connection.ExecuteAsync("spUpdateDeptContact", list, commandType: System.Data.CommandType.StoredProcedure);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
