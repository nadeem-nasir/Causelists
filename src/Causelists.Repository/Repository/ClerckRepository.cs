using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public class ClerckRepository : RepositoryBase,  IClerckRepository
    {
        public ClerckRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.Clerck>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.Clerck>> GetAllAsync()
        {
            string query = @"SELECT cl.*, e.*, p.* FROM clerck cl 
                                LEFT JOIN email e ON cl.ClerckEmailId = e.EmailId
                                LEFT JOIN phone p ON cl.ClerckPhoneId = p.PhoneId";

            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                //    return await connection.GetListAsync<dto.Clerck>();
                var dictionary = new Dictionary<int, dto.Clerck>();

                var ck = await connection.QueryAsync<dto.Clerck, dto.Email, dto.Phone, dto.Clerck>(query,(c, e, p) => {

                    dto.Clerck clerck;
                    if (!dictionary.TryGetValue(c.ClerckId, out clerck)) {
                        dictionary.Add(c.ClerckId, clerck=c);
                    }
                    if (clerck.ClerckEmail == null) {
                        clerck.ClerckEmail = new dto.Email();
                    }
                    clerck.ClerckEmail = e;

                    if (clerck.ClerckPhone == null)
                    {
                        clerck.ClerckPhone = new dto.Phone();
                    }
                    clerck.ClerckPhone = p;
                    return clerck;
                },splitOn:"ClerckId,EmailId,PhoneId");
                return ck;
            }
        }

        public async Task<IEnumerable<dto.Clerck>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Clerck>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.Clerck>> GetWhereAsync(string query, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var clercks =  await connection.GetListAsync<dto.Clerck>(query, filters);

                    foreach (var clerck in clercks)
                    {
                        if (clerck.ClerckEmailId.HasValue && clerck.ClerckEmailId.Value > 0)
                        {
                            clerck.ClerckEmail = await connection.GetAsync<dto.Email>(clerck.ClerckEmailId);
                        }
                        else
                        {
                            clerck.ClerckEmail = new dto.Email();
                        }
                        if (clerck.ClerckPhoneId.HasValue && clerck.ClerckPhoneId.Value > 0)
                        {
                            clerck.ClerckPhone = await connection.GetAsync<dto.Phone>(clerck.ClerckPhoneId.Value);
                        }
                        else
                        {
                            clerck.ClerckPhone = new dto.Phone();
                        }
                    }         
                    return clercks;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.Clerck> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var clerck =  await connection.GetAsync<dto.Clerck>(id);
                if(clerck== null )
                {
                    //not found
                    return null;
                }
                if (clerck.ClerckEmailId.HasValue && clerck.ClerckEmailId.Value > 0)
                {
                    clerck.ClerckEmail = await connection.GetAsync<dto.Email>(clerck.ClerckEmailId);
                }
                else
                {
                    clerck.ClerckEmail = new dto.Email();
                }
                if (clerck.ClerckPhoneId.HasValue && clerck.ClerckPhoneId.Value > 0)
                {
                    clerck.ClerckPhone = await connection.GetAsync<dto.Phone>(clerck.ClerckPhoneId.Value);
                }
                else
                {
                    clerck.ClerckPhone = new dto.Phone();
                }
                return clerck;
            }
        }

        public async Task<int?> InsertAsync(dto.Clerck organization)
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

        public async Task<int?> UpdateAsync(dto.Clerck entityToUpdate)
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

        public async Task<int?> UpdateAsync(dto.ClerckResetInfo entityToUpdate)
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

        public async Task<IEnumerable<dto.Clerck>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListPagedAsync<dto.Clerck>(pageNumber, rowsPerPage, conditions, orderBy, parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.Clerck>> GetClerck(string query, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Clerck>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
