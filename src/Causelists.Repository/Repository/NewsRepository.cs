using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using System.Linq.Expressions;
using dto = Causelists.Common.DTO;
using Microsoft.Extensions.Options;
using Causelists.Common.AppSettings;
using System.Data.SqlClient;
using Dapper;

namespace Causelists.Repository
{
    public class NewsRepository :RepositoryBase, INewsRepository
    {
        
        public NewsRepository(ConnectionString connectionString):base(connectionString) { }
        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.News>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.News>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.News>();
            }
        }

        public async Task<IEnumerable<dto.News>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.News>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.News> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.News>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.News organization)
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

        public async Task<int?> UpdateAsync(dto.News organization)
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

        public async Task<IEnumerable<dto.News>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListPagedAsync<dto.News>(pageNumber, rowsPerPage, conditions, orderBy, parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

/*
 https://www.dcaric.com/blog/entityframework-6-sample-async-repository
 https://cpratt.co/truly-generic-repository/
 
     */
//Task<List<NewsRepository>> GetAsync(Expression<Func<NewsRepository, bool>> predicate) { }
//Task<List<NewsRepository>> GetAllAsync() { }
//Task InsertAsync(NewsRepository news) { }
//Task UpdateAsync(NewsRepository news) { }
//Task DeleteAsync(int id) { }
//private readonly IRepositoryBase _appSettings;
//private readonly IDbConnectionFactory _dbConnectionFactory;


