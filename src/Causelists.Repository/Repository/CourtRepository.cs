using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
using System.Data;
using System.Linq;
namespace Causelists.Repository
{
    public  class CourtRepository: RepositoryBase,  ICourtRepository
    {

        public CourtRepository(ConnectionString connectionString):base(connectionString) { }
        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                var sql =@" DELETE FROM LawyerCourt WHERE CourtId = @CourtId
                            UPDATE[dbo].[Case] SET CaseCourtId = NULL WHERE CaseCourtId = @CourtId
                            DELETE FROM Court WHERE CourtId = @CourtId ";
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var result = await connection.ExecuteAsync(sql, new
                        {
                            CourtId = id
                        }, transaction: transaction);
                        transaction.Commit();
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.Court>> GetAllAsync(int lawyerId, int page, int pageSize)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@page", page);
                param.Add("@pageSize", pageSize);
                connection.Open();
                var result =  await connection.QueryAsync<dto.Court, dto.City, dto.Court>("spLawyerCourts_List_With_Paging",(c,cc)=> 
                {
                    c.CourtCity = cc;
                    return c;

                },param, splitOn: "CityId", commandType: CommandType.StoredProcedure);
                return result;
            }
        }

       








        public async Task<IEnumerable<dto.Court>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Court>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.Court> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var result = await connection.GetAsync<dto.Court>(id);
                if(result!= null && result.CourtCityId.HasValue && result.CourtCityId> 0)
                {
                    result.CourtCity =  await connection.GetAsync<dto.City>(result.CourtCityId);
                }
                return result;
            }
        }

        public async Task<int?> InsertAsync(dto.Court organization)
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

        public async Task<int?> UpdateAsync(dto.Court organization)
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

        public async Task<IEnumerable<dto.Court>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListPagedAsync<dto.Court>(pageNumber, rowsPerPage, conditions, orderBy, parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region search 

        public async Task<IEnumerable<dto.Court>> SearchCourt (string courtName, int lawyerId)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.QueryAsync<dto.Court>("SELECT c.CourtId, c.CourtName, c.CourtCityId FROM  Court c INNER JOIN LawyerCourt lc on c.CourtId = lc.CourtId " +
                    " WHERE lc.LawyerId = @LawyerId AND LOWER(c.CourtName) LIKe @CourtName ORDER BY c.CourtName ", new { LawyerId = lawyerId, CourtName = '%'+courtName.ToLower()+'%' });
            }
        }

        public async Task<dto.Court> GetCourtByName(string courtName, int lawyerId)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var result =  await connection.QueryAsync<dto.Court>("SELECT c.CourtId, c.CourtName, c.CourtCityId FROM  Court c INNER JOIN LawyerCourt lc on c.CourtId = lc.CourtId " +
                    " WHERE lc.LawyerId = @LawyerId AND LOWER(c.CourtName) = @CourtName ORDER BY c.CourtName", new { LawyerId = lawyerId, CourtName =  courtName.ToLower()});
                return result.FirstOrDefault();
            }
        }

        #endregion
    }
}



/* 
        var result = await connection.QueryAsync<dto.Case, dto.Court, dto.Client, dto.Case>("spCases_GetById", (c, cc, client) =>
           {
               c.CaseCourt = cc;
               c.CaseClient = client;
               return c;
           }
           , param, splitOn: "CourtId,ClientId", commandType: CommandType.StoredProcedure);
          return result.FirstOrDefault();

        */

/*using (var connection = MyDapper.CreateConnection(GetConnectionString))
{
    connection.Open();

    return await connection.GetListAsync<dto.Court>();
}*/

/*
string query = @"SELECT crt.CourtId, crt.CourtName, ct.CityId, ct.CityName FROM Court crt
                    INNER JOIN	CITY ct ON crt.CourtCityId = ct.CityId";

using (var connenction = MyDapper.CreateConnection(GetConnectionString))
{
    var dictionary = new Dictionary<int, dto.Court>();
    return await connenction.QueryAsync<dto.Court, dto.City, dto.Court>(query, (crt, ct) => {
        dto.Court court;
        if (!dictionary.TryGetValue(crt.CourtId, out court))
        {
            dictionary.Add(crt.CourtId, court = crt);
        }
        if (crt.CourtCity == null)
        {
            crt.CourtCity = new dto.City();
        }
        court.CourtCity = ct;

        return court;
    }, splitOn: "CityId");
}
*/
