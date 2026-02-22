using System;
using System.Data;
using System.Collections.Generic;
using Causelists.Common.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using dto = Causelists.Common.DTO;
using Causelists.Common.AppSettings;
using Dapper;

namespace Causelists.Repository
{
    public class CaseScheduleTypeRepository :RepositoryBase,ICaseScheduleTypeRepository
    {
        public CaseScheduleTypeRepository(ConnectionString connectionString):base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.CaseScheduleType>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.CaseScheduleType>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.CaseScheduleType>();
            }
        }

        public async Task<IEnumerable<dto.CaseScheduleType>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.CaseScheduleType>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.CaseScheduleType> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.CaseScheduleType>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.CaseScheduleType caseScheduleType)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(caseScheduleType);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.CaseScheduleType CaseScheduleType)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    return await connection.UpdateAsync(CaseScheduleType);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
