using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
using System.Linq;

namespace Causelists.Repository
{
    public class CorporateDepartmentRepository : RepositoryBase, ICorporateDepartmentRepository
    {
        public CorporateDepartmentRepository(ConnectionString connectionString) : base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.CorporateDepartment>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.CorporateDepartment>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {


                connection.Open();

                var sql = @"SELECT * FROM CorporateDepartment; SELECT * FROM CorporateDepartmentContact;";

                using (var multi = await connection.QueryMultipleAsync(sql))
                {
                    var corporateDepartments = multi.Read<dto.CorporateDepartment>().ToList();
                    var corporateDepartmentContacts = multi.Read<dto.CorporateDepartmentContact>().ToList();
                    foreach (var cd in corporateDepartments)
                    {
                        cd.CorporateDepartmentContact = new List<dto.CorporateDepartmentContact>(corporateDepartmentContacts.Where(x => x.CorporateDepartmentId == cd.CorporateDepartmentId));
                    }
                    return corporateDepartments;
                }
            }
        }

        public async Task<IEnumerable<dto.CorporateDepartment>> GetOnlyDepartmentBYClientUserIdAsync(int clientIdentityUserId)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    List<dto.CorporateDepartment> corporateDepartment = new List<dto.CorporateDepartment>();
                    var client = await connection.QueryAsync<dto.Client>("SELECT * FROM Client WHERE IdentityUserId = @IdentityUserId", new { IdentityUserId = clientIdentityUserId });
                    if (client != null)
                    {
                        var cl = client.SingleOrDefault();
                        var departments = await connection.QueryAsync<dto.CorporateDepartment>("SELECT * FROM CorporateDepartment WHERE CorporateClientId = @CorporateClientId", new { CorporateClientId = cl.ClientId });
                        foreach (var dep in departments)
                        {
                            dep.CorporateClient = cl;
                            corporateDepartment.Add(dep);
                        }
                    }
                    return corporateDepartment;
                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }

        public async Task<IEnumerable<dto.CorporateDepartment>> GetAllDepartmentBYClientUserIdAsync(int clientIdentityUserId)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    List<dto.CorporateDepartment> corporateDepartment = new List<dto.CorporateDepartment>();
                    var client = await connection.QueryAsync<dto.Client>("SELECT * FROM Client WHERE IdentityUserId = @IdentityUserId", new { IdentityUserId = clientIdentityUserId });
                    if (client != null && client.Count() > 0)
                    {
                        var cl = client.SingleOrDefault();
                        var departments = await connection.QueryAsync<dto.CorporateDepartment>("SELECT * FROM CorporateDepartment WHERE CorporateClientId = @CorporateClientId", new { CorporateClientId = cl.ClientId });
                        var ids = departments.Select(d => d.CorporateDepartmentId).ToList();
                        var departmentContact = await connection.QueryAsync<dto.CorporateDepartmentContact>("SELECT * FROM CorporateDepartmentContact WHERE CorporateDepartmentId IN  @CorporateDepartmentId ", new { CorporateDepartmentId = ids });
                        foreach (var dep in departments)
                        {
                            dep.CorporateClient = cl;
                            if (departmentContact != null)
                            {
                                dep.CorporateDepartmentContact = departmentContact.Where(cc => cc.CorporateDepartmentId == dep.CorporateDepartmentId).ToList();
                            }
                            corporateDepartment.Add(dep);
                        }
                    }
                    return corporateDepartment;
                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }


        public async Task<IEnumerable<dto.CorporateDepartment>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.CorporateDepartment>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.CorporateDepartment> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var department = await connection.GetAsync<dto.CorporateDepartment>(id);
                if (department != null)
                {
                    var contacts = await connection.GetListAsync<dto.CorporateDepartmentContact>("WHERE CorporateDepartmentId = @CorporateDepartmentId", new { CorporateDepartmentId = id });
                    if (contacts != null)
                    {
                        department.CorporateDepartmentContact = contacts.ToList();
                    }
                }
                return department;
            }
        }

        public async Task<int?> InsertAsync(dto.CorporateDepartment organization)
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

        public async Task<int?> UpdateAsync(dto.CorporateDepartment department)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    DynamicParameters p = new DynamicParameters();
                    p.Add("clientid", department.CorporateClientId);
                    p.Add("deptid", department.CorporateDepartmentId);
                    p.Add("deptname", department.CorporateDepartmentName);
                    p.Add("description", department.CorporateDepartmentDescription);
                    p.Add("person", department.CorporateDepartmentContactPerson);

                    return await connection.ExecuteAsync("spUpdateDept", p, commandType: System.Data.CommandType.StoredProcedure);
                    //    return await connection.UpdateAsync(organization);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> MergeAsync(dto.CorporateDepartment department)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    var result = await connection.UpdateAsync(department);
                    //merg department 
                    //Todo:Demartid??
                    const string sql = @"
                                merge into CorporateDepartmentContact as Target
                                using (select @CorporateDepartmentContactId  as CorporateDepartmentContactId) as Source
                                on (Target.CorporateDepartmentContactId = Source.CorporateDepartmentContactId)
                                when matched then
                                update set Target.CorporateDepartmentEmail = @CorporateDepartmentEmail, Target.CorporateDepartmentPhone = @CorporateDepartmentPhone
                                when not matched by Target then
                                insert (CorporateDepartmentId, CorporateDepartmentEmail, CorporateDepartmentPhone)
                                values (@CorporateDepartmentId , @CorporateDepartmentEmail, @CorporateDepartmentPhone ); ";

                   
                    foreach (var item in department.CorporateDepartmentContact)
                    {
                        connection.Execute(sql, new
                        {
                            CorporateDepartmentContactId = item.CorporateDepartmentContactId,
                            CorporateDepartmentId = department.CorporateDepartmentId,
                            CorporateDepartmentEmail = item.CorporateDepartmentEmail,
                            CorporateDepartmentPhone = item.CorporateDepartmentPhone
                        });
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
