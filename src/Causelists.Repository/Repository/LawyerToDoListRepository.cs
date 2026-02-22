using System;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;
namespace Causelists.Repository
{
    public  class LawyerToDoListRepository: RepositoryBase, ILawyerToDoListRepository
    {
        public LawyerToDoListRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    //var isDeleted = await connection.ExecuteAsync("DELETE FROM LawyerToDoList   WHERE ToDoListId @ToDoListId  " , new { ToDoListId = id });
                    //if (isDeleted > 0)
                    //{
                        return await connection.DeleteAsync<dto.LawyerToDoList>(id);
                    //}
                    //return 0;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.LawyerToDoList>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.LawyerToDoList>();
            }
        }

        public async Task<IEnumerable<dto.LawyerToDoList>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.LawyerToDoList>(filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.LawyerToDoList> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.LawyerToDoList>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.LawyerToDoList organization)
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

        public async Task<int?> UpdateAsync(dto.LawyerToDoList organization)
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
    }
}
