using System;
using System.Data;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
using System.Linq;
namespace Causelists.Repository
{
    public class ClientRepository: RepositoryBase, IClientRepository
    {
        public ClientRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                var sql = @"                                   
                            DELETE FROM LawyerClient WHERE ClientId = @ClientId
                            UPDATE [dbo].[Case] SET CaseClientId = NULL , CaseClientDepartmentId = NULL
                            WHERE CaseClientId = @ClientId
                            DELETE FROM CaseSchedule WHERE CaseDepartmentId IN  @CaseClientDepartmentId
                            DELETE FROM ClientDepartment WHERE ClientId = @ClientId                           
                            DELETE FROM Client WHERE ClientId = @ClientId
                            DELETE FROM Address WHERE AddressId = @AddressId
                            DELETE FROM Email WHERE EmailId =@EmailId
                            DELETE FROM Phone WHERE PhoneId =@PhoneId
                            DELETE FROM Phone WHERE PhoneId =@PhoneId2";
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var departments = await connection.GetListAsync<dto.ClientDepartment>("WHERE ClientId = @ClientId", new { ClientId = id });
                    var ids = departments.Select(d => d.ClientDepartmentId).ToList();
                    var  client = await connection.GetAsync<dto.Client>(id);
                    if (client != null)
                    {
                        using (var transaction = connection.BeginTransaction())
                        {                        
                            var result =  await connection.ExecuteAsync(sql, new
                            {
                                AddressId = client.ClientAddressId,
                                EmailId = client.ClientEmailId,
                                PhoneId = client.ClientPhoneId,
                                PhoneId2 = client.ClientPhoneId2,
                                ClientId = id,
                                CaseClientDepartmentId = ids
                            },  transaction: transaction);
                            transaction.Commit();
                            return result;
                        }
                    }
                    else
                    {
                        return -1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.Client>> GetAllAsync(int lawyerId)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

              const string query = @"SELECT c.ClientId, c.ClientName, c.ClientDescriptions, a.AddressId, a.AddressCompleteDetail, e.EmailId, e.EmailValue, p.PhoneId, p.PhoneNumber, p2.PhoneId as ClientPhoneId2, p2.PhoneNumber as PhoneNumber2
                                        FROM client c 
                                        LEFT JOIN email e ON e.EmailId = c.ClientEmailId 
                                        LEFT JOIN Address a ON a.AddressId = c.ClientAddressId
                                        LEFT JOIN Phone p ON p.PhoneId = c.ClientPhoneId 
                                        LEFT JOIN Phone p2 ON p.PhoneId = c.ClientPhoneId2
                                        INNER JOIN LawyerClient lc on c.ClientId = lc.ClientId
                                        WHERE lc.LawyerId = @lawyerId ORDER BY c.ClientName";
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);

                var lookup = new Dictionary<int, dto.Client>();

                return  await connection.QueryAsync<dto.Client, dto.Address, dto.Email, dto.Phone, dto.Client>(query, (c,a, e, p) =>
                      {
                          dto.Client client;
                          if (!lookup.TryGetValue(c.ClientId, out client))
                          {
                            lookup.Add(c.ClientId, client=c );
                          }

                           if (client.ClientAddress == null)
                           {
                               client.ClientAddress = new dto.Address();

                           }
                          client.ClientAddress = a;
                           
                           if (client.ClientEmail == null)
                           {
                               client.ClientEmail = new dto.Email();

                           }
                          client.ClientEmail = e;
                          if (client.ClientPhone == null)
                           {
                               client.ClientPhone = new dto.Phone();
                           }
                          client.ClientPhone = p;
                          return client;
                      }, param, splitOn: "ClientId,AddressId,EmailId,PhoneId");
            }
        }

        /*filter clients */
        public async Task<IEnumerable<dto.Client>> GetAllAsync(int clientTypeId, int lawyerId)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    const string query = @"SELECT c.ClientId, c.ClientName, c.ClientDescriptions, c.ClientTypeId, c.IdentityUserId  
                                        FROM client c 
                                        LEFT JOIN LawyerClient lc on c.ClientId = lc.ClientId
                                        WHERE c.Identityuserid IS NULL AND c.ClientTypeId = @ClientTypeId AND lc.LawyerId = @LawyerId ORDER BY c.ClientName";
                    return await connection.QueryAsync<dto.Client>(query, new { ClientTypeId = clientTypeId, LawyerId = lawyerId });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /*end filters clients*/
        public async Task<IEnumerable<dto.Client>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Client>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<IEnumerable<dto.Client>> GetWhereAsync(string sql, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Client>(sql, filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /* 
         
             public async Task<IEnumerable<dto.Case>> GetAllByLawyerIdAsync(int lawyerId, int page, int pageSize)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@page", page);
                param.Add("@pageSize", pageSize);
                connection.Open();
                return await connection.QueryAsync<dto.Case, dto.Court, dto.Client, dto.ClientDepartment, dto.Case>("spCases_List_With_Paging", (c, cc, client, cd) => 
                {
                    c.CaseCourt = cc;
                    c.CaseClient = client;
                    c.CaseClientDepartment = cd;
                    return c;
                }, param, splitOn: "CourtId,ClientId,ClientDepartmentId", commandType: CommandType.StoredProcedure);
            }
        }
             */
        public async Task<IEnumerable<dto.ClientsWithPendingAmounts>> GetClientsWithPendingAmounts( int Id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return  await connection.QueryAsync<dto.ClientsWithPendingAmounts, dto.Phone, dto.ClientsWithPendingAmounts>("spCases_PendingAmounts",(c, p)=>
                    {
                        c.ClientPhone = p;
                        return c;
                    } , new { lawyerId = Id}, splitOn: "LawyerId", commandType: CommandType.StoredProcedure );              
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<dto.Client> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var client = await connection.GetAsync<dto.Client>(id);

                if (client.ClientEmailId.HasValue && client.ClientEmailId.Value > 0)
                {
                    client.ClientEmail= await connection.GetAsync<dto.Email>(client.ClientEmailId);
                }
                else
                {
                    client.ClientEmail = new dto.Email();
                }
                if (client.ClientPhoneId.HasValue && client.ClientPhoneId.Value > 0)
                {
                    client.ClientPhone = await connection.GetAsync<dto.Phone>(client.ClientPhoneId.Value);
                }
                else
                {
                    client.ClientPhone = new dto.Phone();
                }

                //phone2
                if (client.ClientPhoneId2.HasValue && client.ClientPhoneId2.Value > 0)
                {
                    client.ClientPhone2 = await connection.GetAsync<dto.Phone>(client.ClientPhoneId2.Value);
                }
                else
                {
                    client.ClientPhone2 = new dto.Phone();
                }
                //endphone2
                if (client.ClientAddressId.HasValue && client.ClientAddressId.Value > 0)
                {
                    client.ClientAddress = await connection.GetAsync<dto.Address>(client.ClientAddressId.Value);
                }
                else
                {
                    client.ClientAddress = new dto.Address();
                }
                var dep = await connection.GetListAsync<dto.ClientDepartment>("WHERE ClientId = @ClientId", new { ClientId = id });
                if (dep.Count() > 0)
                {
                    client.ClientDepartment = dep.ToList(); ;
                }
                return client;
            }
        }

        public async Task<int?> InsertAsync(dto.Client organization)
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

        public async Task<int?> UpdateAsync(dto.Client organization)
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
        public async Task<IEnumerable<dto.Client>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListPagedAsync<dto.Client>(pageNumber, rowsPerPage, conditions, orderBy, parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.Client>> GetListPagedAsync(int lawyerId, int pageNumber, int pageSize)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@page", pageNumber);
                param.Add("@pageSize", pageSize);

                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var result = await connection.QueryAsync<dto.Client, dto.Address, dto.Email, dto.Phone, dto.Phone,  dto.Client>("spLawyerClients_List_With_Paging", (c, a, e, p,p2) =>
                    {
                        c.ClientAddress = a;
                        c.ClientEmail = e;
                        c.ClientPhone = p;
                        c.ClientPhone2 = p2;
                        return c;
                    }, param, splitOn: "ClientId,AddressId,EmailId,PhoneId, PhoneId", commandType: CommandType.StoredProcedure);
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public async Task<dto.Client> GetclientByPhoneNumberAsync(int lawyerId, string phoneNumber1, string phoneNumber2)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@phoneNumber1", phoneNumber1);
                param.Add("@phoneNumber2", phoneNumber2);
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var result = await connection.QueryAsync<dto.Client, dto.Address, dto.Email, dto.Phone,  dto.Client>("spLawyerClientByPhoneNumber", (c, a, e, p) =>
                    {
                        c.ClientAddress = a;
                        c.ClientEmail = e;
                        c.ClientPhone = p;               
                        return c;
                    }, param, splitOn: "ClientId,AddressId,EmailId,PhoneId", commandType: CommandType.StoredProcedure);

                    return result.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<dto.Client> GetclientDepartmentByPhoneNumberAsync(int lawyerId, int clientId, string phoneNumber1, string phoneNumber2)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@clientId", clientId);
                param.Add("@phoneNumber1", phoneNumber1);
                param.Add("@phoneNumber2", phoneNumber2);
                var clientDictionary = new Dictionary<int, dto.Client>();
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var result = await connection.QueryAsync<dto.Client, dto.ClientDepartment, dto.Client>("spLawyerClientDepartmentByPhoneNumber", (c, d) =>
                    {
                        dto.Client clientEntry;
                        if (!clientDictionary.TryGetValue(c.ClientId, out clientEntry))
                        {
                            clientEntry = c;
                            clientEntry.ClientDepartment = new List<dto.ClientDepartment>();
                            clientDictionary.Add(clientEntry.ClientId, clientEntry);
                        }
                        clientEntry.ClientDepartment.Add(d);
                        return clientEntry;                       
                    }, param, splitOn: "ClientDepartmentId", commandType: CommandType.StoredProcedure);
                    return result.FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
