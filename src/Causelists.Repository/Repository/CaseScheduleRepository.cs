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
    public class CaseScheduleRepository : RepositoryBase, ICaseScheduleRepository
    {
        public CaseScheduleRepository(ConnectionString connectionString) : base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.DeleteAsync<dto.CaseSchedule>(id);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task<IEnumerable<dto.CaseSchedule>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();

                return await connection.GetListAsync<dto.CaseSchedule>();
            }
        }

        public async Task<IEnumerable<dto.CaseSchedule>> GetAllAsync(int lawyerId, int clientId)
        {
            try
            {
               
             var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@clientId", clientId);
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    var result = await connection.QueryAsync<dto.CaseSchedule, dto.ClientDepartment, dto.CaseScheduleType, dto.CaseSchedule>("spCases_Schedule_List", (cs, cd, cst) =>
                   {
                       cs.ClientDepartment = cd;
                       cs.caseScheduleType = cst;
                       return cs;
                   }
                    , param, splitOn: "ClientDepartmentId, CaseScheduleTypeId", commandType: CommandType.StoredProcedure);
                    return result;
                }      
                }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<dto.ScheduleInfoEmailDTO> GetAllByScheduleTypeAsync(int caseScheduleTypeId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@caseScheduleTypeId", caseScheduleTypeId);
                var scheduleInfoEmailDictionary = new Dictionary<int, dto.ScheduleInfoEmailDTO>();
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    var result = connection.Query<dto.ScheduleInfoEmailDTO, dto.Lawyer, dto.Client,  dto.CaseSchedule,  dto.CaseScheduleType, dto.Case, dto.ScheduleInfoEmailDTO>("spCases_Schedule_List_ALL", (cse,  l, cl, cs, cst, c) =>
                    {
                        dto.ScheduleInfoEmailDTO scheduleInfoEmailDTOEntry;
                        if(!scheduleInfoEmailDictionary.TryGetValue(c.CaseClientDepartmentId.Value, out scheduleInfoEmailDTOEntry))
                        {
                            scheduleInfoEmailDTOEntry = cse; ;
                            scheduleInfoEmailDTOEntry.ClientInfo = cl;
                            scheduleInfoEmailDTOEntry.ScheduleInfo = cs;
                            scheduleInfoEmailDTOEntry.CaseScheduleTypeInfo = cst;
                            scheduleInfoEmailDTOEntry.LawyerInfo = l;
                            scheduleInfoEmailDictionary.Add(c.CaseClientDepartmentId.Value, scheduleInfoEmailDTOEntry);
                        }
                        scheduleInfoEmailDTOEntry.CaseInfo.Add(c);                    
                    return scheduleInfoEmailDTOEntry;
                    }
                    , param, splitOn: "LawyerId,ClientId,CaseScheduleId,CaseScheduleTypeId,CaseId", commandType: CommandType.StoredProcedure);                  
                    return result.Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<dto.ScheduleInfoEmailDTO> SentAllCasesByDepartmentId(int caseDepartmentId)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@caseDepartmentId", caseDepartmentId);
                var scheduleInfoEmailDictionary = new Dictionary<int, dto.ScheduleInfoEmailDTO>();
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var result = connection.Query<dto.ScheduleInfoEmailDTO, dto.Lawyer, dto.Client,  dto.Case, dto.ScheduleInfoEmailDTO>("spCases_Schedule_List_ByDeptId", (cse, l, cl,  c) =>
                    {
                        dto.ScheduleInfoEmailDTO scheduleInfoEmailDTOEntry;
                        if (!scheduleInfoEmailDictionary.TryGetValue(c.CaseClientDepartmentId.Value, out scheduleInfoEmailDTOEntry))
                        {
                            scheduleInfoEmailDTOEntry = cse; ;
                            scheduleInfoEmailDTOEntry.ClientInfo = cl;
                            //scheduleInfoEmailDTOEntry.ScheduleInfo = cs;
                            //scheduleInfoEmailDTOEntry.CaseScheduleTypeInfo = cst;
                            scheduleInfoEmailDTOEntry.LawyerInfo = l;
                            scheduleInfoEmailDictionary.Add(c.CaseClientDepartmentId.Value, scheduleInfoEmailDTOEntry);
                        }
                        scheduleInfoEmailDTOEntry.CaseInfo.Add(c);
                        return scheduleInfoEmailDTOEntry;
                    }
                    , param, splitOn: "LawyerId,ClientId,CaseId", commandType: CommandType.StoredProcedure);
                    return result.Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public async Task<IEnumerable<dto.CaseSchedule>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.CaseSchedule>(filters);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.CaseSchedule> GetByIdAsync(int id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetAsync<dto.CaseSchedule>(id);
            }
        }

        public async Task<int?> InsertAsync(dto.CaseSchedule caseSchedule)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.InsertAsync(caseSchedule);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> InsertAsync(ICollection<dto.CaseSchedule> caseSchedule)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    foreach (var schedule  in caseSchedule)
                    {
                        var days = (CaseScheduleType)schedule.CaseScheduleTypeId;                      
                        schedule.CaseNextScheduleDateTime = System.DateTime.UtcNow.AddDays((int)days);
                    }
                    connection.Open();
                    return await connection.ExecuteAsync(@"IF NOT EXISTS (SELECT * FROM CaseSchedule
                   WHERE CaseScheduleTypeId = @CaseScheduleTypeId AND  CaseDepartmentId = @CaseDepartmentId  )
                   BEGIN
                    INSERT INTO CaseSchedule VALUES(@CaseScheduleTypeId, @CaseDepartmentId, @CaseNextScheduleDateTime) END ", caseSchedule);
                    //return await connection.ExecuteAsync("INSERT INTO CaseSchedule VALUES(@CaseScheduleTypeId, @CaseDepartmentId, @CaseNextScheduleDateTime) ", caseSchedule);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateAsync(dto.CaseSchedule caseSchedule)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();

                    return await connection.UpdateAsync(caseSchedule);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
