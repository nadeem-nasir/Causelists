using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public  class ToDoListRepository : RepositoryBase, IToDoListRepository
    {
        public ToDoListRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var isDeleted = await connection.ExecuteAsync("DELETE FROM LawyerToDoList   WHERE ToDoListId = @ToDoListId  ", new { ToDoListId = id });
                    if (isDeleted > 0)
                    {
                        return await connection.DeleteAsync<dto.ToDoList>(id);
                    }
                    return 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.ToDoList>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.ToDoList>();
            }
        }

        public async Task<IEnumerable<dto.ToDoList>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.ToDoList>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.ToDoList> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.ToDoList>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.ToDoList toDoList)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                   var result =  await connection.InsertAsync(toDoList);
                    if (result.HasValue && toDoList.LawyerId > 0)
                    {
                        await connection.ExecuteAsync("INSERT INTO LawyerToDoList VALUES(@LawyerId, @ToDoListId)", new { LawyerId = toDoList.LawyerId, ToDoListId = result.Value });
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.ToDoList organization)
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


        public async Task<IEnumerable<dto.ToDoList>> GetListPagedAsync(int pageNumber, int rowsPerPage, string conditions, string orderBy, object parameters = null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListPagedAsync<dto.ToDoList>(pageNumber, rowsPerPage, conditions, orderBy, parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<dto.ToDoList>> GetToDoListByLawyerId(int lawyerId)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    string query = @" SELECT todo.*
                                      FROM ToDoList todo
                                      INNER JOIN LawyerToDoList ltodo ON todo.ToDoListId = ltodo.ToDoListId
                                      WHERE ltodo.LawyerId = @LawyerId";
                    return await connection.QueryAsync<dto.ToDoList>(query, new { LawyerId = lawyerId });
                } 
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
