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
    public class CaseRepository : RepositoryBase, ICaseRepository
    {
        public CaseRepository(ConnectionString connectionString) : base(connectionString) { }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    var sql = @"  DELETE FROM CaseHearingHistory WHERE CaseId = @CaseId
                                  DELETE FROM CasePayment WHERE CaseId = @CaseId
                                  DELETE FROM LawyerCase WHERE CaseId = @CaseId
                                  DELETE FROM NotePicture WHERE NoteId IN @NoteIds
                                  DELETE FROM Note WHERE  CaseId = @CaseId
                                  DELETE FROM TypeOfCase WHERE CaseId = @CaseId
                                  DELETE FROM [dbo].[Case] WHERE CaseId = @CaseId ";
                    connection.Open();
                    var notes = await connection.GetListAsync<dto.Note>("WHERE CaseId = @CaseId ", new { CaseId = id });
                    var ids = notes.Select(d => d.NoteId).ToList();
                    using (var transaction = connection.BeginTransaction())
                    {
                        var result = await connection.ExecuteAsync(sql, new
                        {
                            CaseId = id,
                            NoteIds = ids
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
        public async Task<IEnumerable<dto.CasesCount>> GetCounts(int Id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                //var param = new DynamicParameters();
                //param.Add("@lawyerId", Id);
                var param = new { lawyerId = Id };
                var counts = await connection.QueryAsync<dto.CasesCount>("spCasesCount", param, commandType: CommandType.StoredProcedure);
                return counts;
            }
        }
        public async Task<IEnumerable<dto.Case>> GetAllAsync()
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                return await connection.GetListAsync<dto.Case>();
            }
        }

        public async Task<IEnumerable<dto.Case>> GetAllByLawyerIdAsync(int lawyerId, int page, int pageSize, string searchString = "")
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@page", page);
                param.Add("@pageSize", pageSize);
                if(!string.IsNullOrWhiteSpace(searchString))
                {
                    param.Add("@searchString", searchString);
                }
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

        public async Task<IEnumerable<dto.Case>> GetAllCloseCasesByLawyerIdAsync(int lawyerId, int page, int pageSize)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@page", page);
                param.Add("@pageSize", pageSize);
                connection.Open();
                return await connection.QueryAsync<dto.Case, dto.Court, dto.Client, dto.ClientDepartment, dto.Case>("spCases_Close_List_With_Paging", (c, cc, client, cd) =>
                {
                    c.CaseCourt = cc;
                    c.CaseClient = client;
                    c.CaseClientDepartment = cd;
                    return c;
                }, param, splitOn: "CourtId,ClientId,ClientDepartmentId", commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<dto.Case>> GetAllByDepartmentClientIdAsync(int clientId, int pageNumber, int pageSize, int departmentId = 0)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    var param = new DynamicParameters();
                    param.Add("@clientId", clientId);
                    param.Add("@departmentId", departmentId);
                    param.Add("@page", pageNumber);
                    param.Add("@pageSize", pageSize);
                    connection.Open();
                    return await connection.QueryAsync<dto.Case>("spCorporateCases_List_With_Paging", param, commandType: CommandType.StoredProcedure);
                    //var d = await connection.QueryAsync<dto.Case>("select * from vwCorporateCases");
                    //return d;
                }
            }
            catch (Exception ex)
            {
                throw ex.InnerException;
            }
        }
        public async Task<IEnumerable<dto.Case>> GetByCaseNextDate(DateTime casedate, int Id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var param = new DynamicParameters();
                param.Add("@casedate", casedate);
                param.Add("@lawyerId", Id);
                return await connection.QueryAsync<dto.Case, dto.Client, dto.Case>("spCases_NextDate",(c, client)=>
                {
                    c.CaseClient = client;
                    return c;
                }, param, splitOn: "Spliton1", commandType: CommandType.StoredProcedure);
            }
        }

        /* 
        return await connection.QueryAsync<dto.Case, dto.Court, dto.Client, dto.ClientDepartment, dto.Case>("spCases_Close_List_With_Paging", (c, cc, client, cd) =>
                {
                    c.CaseCourt = cc;
                    c.CaseClient = client;
                    c.CaseClientDepartment = cd;
                    return c;
                }, param, splitOn: "CourtId,ClientId,ClientDepartmentId", commandType: CommandType.StoredProcedure); 
             
        */
        public async Task<IEnumerable<dto.Case>> GetByCasePendingNextDate(DateTime casedate, int Id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {

                connection.Open();
                var param = new DynamicParameters();
                param.Add("@casedate", casedate);
                param.Add("@lawyerId", Id);
                return await connection.QueryAsync<dto.Case, dto.Client, dto.Case>("spCases_Pending_NextDate", (c, client) =>
                {
                    c.CaseClient = client;
                    return c;
                }, param, splitOn: "Spliton1", commandType: CommandType.StoredProcedure);
                //return await connection.QueryAsync<dto.Case>("spCases_Pending_NextDate", param, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<dto.DailyCauselistEmailDTO>> GetByCaseNextDate(DateTime casedate)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var orderEntityDictionary = new Dictionary<int, dto.DailyCauselistEmailDTO>();
                connection.Open();
                var param = new DynamicParameters();
                param.Add("@casedate", casedate);               
                var result =  await connection.QueryAsync<dto.Case, dto.DailyCauselistEmailDTO, dto.DailyCauselistEmailDTO>("spCases_NextDate", (c,l) =>
                {
                    dto.DailyCauselistEmailDTO dailyCauselistEmailDTOEntry = new dto.DailyCauselistEmailDTO();
                   if (!orderEntityDictionary.TryGetValue(l.LawyerId, out dailyCauselistEmailDTOEntry))
                    {
                        dailyCauselistEmailDTOEntry = l;
                        orderEntityDictionary.Add(dailyCauselistEmailDTOEntry.LawyerId, l);
                    }                  
                    dailyCauselistEmailDTOEntry.CaseInfo.Add(c);
                    return dailyCauselistEmailDTOEntry;
                },  param, splitOn: "Spliton1", commandType: CommandType.StoredProcedure);
                return result.Distinct().ToList();
            }
        }

        public async Task<IEnumerable<dto.Case>> getByLatest(int Id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", Id);
                connection.Open();
                return await connection.QueryAsync<dto.Case>("spCases_Top10", param, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<dto.Case>> GetCaseFilter(DateTime caseDateFirst, int Id, int page, int size)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@casedatefirst", caseDateFirst);
                param.Add("@lawyerId", Id);
                param.Add("@page", page);
                param.Add("@pageSize", size);
                connection.Open();
                return await connection.QueryAsync<dto.Case>("spCases_Filter", param, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<dto.Client>> GetClients(int clientTypeId, int Id)
        {
            using (var connenction = MyDapper.CreateConnection(GetConnectionString))
            {
                var param = new DynamicParameters();
                param.Add("@lawyerId", Id);
                param.Add("clientTypeId", clientTypeId);
                connenction.Open();
                return await connenction.QueryAsync<dto.Client>("spClients", param, commandType: CommandType.StoredProcedure);
            }
        }
        public async Task<IEnumerable<dto.Case>> GetByCaseIsSensitive(int Id)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var param = new DynamicParameters();
                param.Add("@lawyerId", Id);
                return await connection.QueryAsync<dto.Case>("spCases_Sensitive", param, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<dto.Case>> GetByCaseCourtId(int lawyerId, int courtId)
        {
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var param = new DynamicParameters();
                param.Add("@lawyerId", lawyerId);
                param.Add("@courtId", courtId);
                return await connection.QueryAsync<dto.Case>("spCases_List_By_CourtId", param, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<dto.Case>> GetWhereAsync(object filters)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListAsync<dto.Case>(filters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.Case> GetByIdAsync(int id)
        {

            var param = new DynamicParameters();
            param.Add("@caseId", id);
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var result = await connection.QueryAsync<dto.Case, dto.Court, dto.Client, dto.Email, dto.Case>("spCases_GetById", (c, cc, client, email) =>
                {
                    c.CaseCourt = cc;
                    c.CaseClient = client;
                    if (client != null)
                    {
                        c.CaseClient.ClientEmail = email;
                    }
                    return c;
                }
                , param, splitOn: "CourtId,ClientId,EmailId", commandType: CommandType.StoredProcedure);
                return result.FirstOrDefault();
            }
        }

        public async Task<IEnumerable<dto.Case>> GetByClientIdAsync(int caseClientId)
        {
            var param = new DynamicParameters();
            param.Add("@caseClientId", caseClientId);
            using (var connection = MyDapper.CreateConnection(GetConnectionString))
            {
                connection.Open();
                var result = await connection.QueryAsync<dto.Case, dto.Court, dto.Client,dto.Email, dto.Case>("spCases_GetClientId", (c, cc, client, email) =>
                {
                    c.CaseCourt = cc;
                    c.CaseClient = client;
                    if (client != null)
                    {
                        c.CaseClient.ClientEmail = email;
                    }
                    return c;
                }
                , param, splitOn: "CourtId,ClientId,EmailId", commandType: CommandType.StoredProcedure);
                return result;
            }
        }


        public async Task<int?> InsertAsync(dto.Case organization)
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

        public async Task<int?> UpdateAsync(dto.Case caseData)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var result = await connection.UpdateAsync(caseData);
                    await connection.ExecuteAsync(" UPDATE [dbo].[LawyerCase]  SET ClerckId = @ClerckId   WHERE CaseId = @caseId", new { CaseId = caseData.CaseId, ClerckId = caseData.CaseClerckId });
                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

       

        public async Task<int?> ChangeCaseCourtAsync(dto.CaseChangeCourt entityToUpdate)
        {
            try
            {

                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync(" UPDATE [dbo].[Case] SET CaseCourtId = @CaseCourtId Where CaseId IN  @CaseId",
                        new
                        {
                            CaseCourtId = entityToUpdate.NewSelectedCourt.CourtId,
                            CaseId = entityToUpdate.SelectedCaseList.Select(x => x.CaseId).ToList()
                        });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> ChangeCaseCourtAsync(int caseId, int courtId)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync(" UPDATE [dbo].[Case] SET CaseCourtId = @CaseCourtId Where CaseId =  @CaseId  ",
                        new
                        {
                            CaseCourtId = courtId,
                            CaseId = caseId
                        });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> UpdateCaseWithPendingAmountAsync(dto.ClientsWithPendingAmounts entityToUpdate)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync(" UPDATE [dbo].[Case] SET CaseRemainingAmount = @CaseRemainingAmount Where CaseId =  @CaseId",
                        new
                        {
                            CaseRemainingAmount = entityToUpdate.CaseRemainingAmount,
                            CaseId = entityToUpdate.CaseId
                        });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<int?> MarkCaseCloseAsync( int caseId)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.ExecuteAsync(" UPDATE [dbo].[Case] SET CaseCloseDate = @CaseCloseDate, CaseDeletedDate= @CaseDeletedDate  Where CaseId =  @CaseId",
                        new
                        {
                            CaseCloseDate = System.DateTime.UtcNow,
                            CaseDeletedDate = System.DateTime.UtcNow,
                            CaseId = caseId
                        });
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        #region Search cases with phone number
        public async Task<IEnumerable<dto.CaseInfoSearchDto>> GetAllCasesByPhoneNumberAsync(string phoneNumber, int lawyerId = 0)
        {
            try
            {
                var param = new DynamicParameters();
                param.Add("@phoneNumber", phoneNumber);
                param.Add("@lawyerId", lawyerId);
                //var caseInfoDictionary = new Dictionary<int, dto.CaseInfoSearchDto>();
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    var result = await connection.QueryAsync<dto.CaseInfoSearchDto, dto.Lawyer, dto.CaseInfoSearchDto>("spCasesByPhoneNumber", (c, l) =>
                    {
                        c.LawyerInfo = l;
                        return c;
                    }, param, splitOn: "LawyerId", commandType: CommandType.StoredProcedure);

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw ex;
           }
        }
        #endregion
    }
}

#region import and export 

//public async Task<int?> ImportCaseAsync(int lawyerId, ICollection<dto.CaseInfoImportExportDto> caseInfoList)
//{

//    try
//    {

//        using (var connection = MyDapper.CreateConnection(GetConnectionString))
//        {
//            connection.Open();
//using (var transaction = connection.BeginTransaction())
//{
//    //transaction.Commit();
//}

//{
//foreach (var caseImportDto in caseInfoList)
//{

//}
//await this._courtRepository.GetCourtByName("", lawyerId);

//await this._courtRepository.InsertAsync(new dto.Court { });

//await this._clientRepository.GetclientByPhoneNumberAsync(lawyerId, "", "");

////email
////phone 
//this._emailRepository.InsertAsync();
//this._phoneRepository.InsertAsync();
//await this._clientRepository.InsertAsync(new dto.Client { });
//search court
//insert court
//search client
//insert client
//insert client email and phone 
//insert departments
//make it ready
//insert case
//return result 
//        return 0;
//    }
//    catch (Exception ex)
//    {
//        throw ex.InnerException;
//    }
//}
#endregion




/* 
 public async Task<IEnumerable<dto.CaseHearingHistory>> GetListPagedAsync(int pageNumber, int rowsPerPage, 
 string conditions, string orderBy, object parameters = null)
        {
            try
            {
                using (var connection = MyDapper.CreateConnection(GetConnectionString))
                {
                    connection.Open();
                    return await connection.GetListPagedAsync<dto.CaseHearingHistory>(pageNumber, rowsPerPage, 
                    conditions, orderBy, parameters);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
     */
