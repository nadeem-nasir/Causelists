using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;

namespace Causelists.Repository
{
    public class LawyerRepository : RepositoryBase ,ILawyerRepository
    {
        public LawyerRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.DeleteAsync<dto.Lawyer>(id);
            }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.Lawyer>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

               return await connection.GetListAsync<dto.Lawyer>();
            }
        }

        public async Task<IEnumerable<dto.Lawyer>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Lawyer>(filters);
                    
                }
            }
            catch(Exception ex )
            {
                throw ex;
            }
        }

        public async Task<dto.Lawyer> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.Lawyer>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.Lawyer lawyer)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                    return await connection.InsertAsync(lawyer);

            }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.Lawyer lawyer)
        {
                try
                {
                    using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.UpdateAsync(lawyer);
                }
                }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region profile 
        
        public async Task<IEnumerable<dto.LawyerShortProfile>> GetLawyersNearToExpireDate(string query, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.QueryAsync<dto.LawyerShortProfile>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.LawyerProfile>> GetLawyerProfile(string query, object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.LawyerProfile>(query, filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<int> UpdateLawyerPartial(string sql , object param= null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync(sql, param);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.LawyerProfile lawyer)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.UpdateAsync(lawyer);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.Lawyer>> SearchLawyer(string city) {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.QueryAsync<dto.Lawyer, dto.Phone, dto.Lawyer>("spSearchLawyer",(l, p)=> 
                {
                    l.LawyerPhone = p;
                    return l;
                } , new { cityname = city }, splitOn: "PhoneId", commandType: System.Data.CommandType.StoredProcedure);
            }
        }
        #endregion
    }
}

//var result = await connection.QueryAsync<dto.Case, dto.Court, dto.Client, dto.Case>("spCases_GetById", (c, cc, client) =>
//{
//    c.CaseCourt = cc;
//    c.CaseClient = client;
//    return c;
//}
//                , param, splitOn: "CourtId,ClientId", commandType: CommandType.StoredProcedure);
//                return result.FirstOrDefault();

//need to check, how to add where class?
//connection.SqlGenerator.
//await connection..GetWhereAsync<dto.Organization>(filters);
//var user = connection.GetList<User>(new { Age = 10 }); 
//var user = connection.GetList<User>("where age = 10 or Name like '%Smith%'");  
// "where age = 10 or Name like '%Smith%'","Name desc"
// https://github.com/ericdc1/Dapper.SimpleCRUD/blob/5fea7e0696870894b5a75f4d3daf52ecb747e775/README.md