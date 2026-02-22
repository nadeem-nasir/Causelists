using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Causelists.Service.Interfaces;
using Causelists.Common.Interfaces;
using dto = Causelists.Common.DTO;
using System.Threading.Tasks;
using System.Globalization;

namespace Causelists.Service.Services
{
    public class CaseService : ServiceBase, ICaseService
    {
        private readonly ICaseRepository _caseRepository;
        private readonly ILawyerCaseRepository _lawyerCaseRepository;
        private readonly ICourtRepository _courtRepository;
        private readonly ILawyerCourtRepository _lawyerCourtRepository;
        private readonly ICasePaymentRepository _casePaymentRepository;
        private readonly IClientRepository _clientRepository;
        //private readonly IEmailRepository _emailRepository;
        //private readonly IPhoneRepository _phoneRepository;
        //Service

        private readonly ICourtService _courtService;
        private readonly IClientService _clientService;
        public CaseService(ICaseRepository caseRepository,

            ILawyerCaseRepository lawyerCaseRepository, ICourtRepository courtRepository, ILawyerCourtRepository lawyerCourtRepository,
            ICasePaymentRepository casePaymentRepository, IClientRepository clientRepository,
            IEmailRepository emailRepository,
            IPhoneRepository phoneRepository, 
            ICourtService courtService, 
            IClientService clientService)
        {
            this._caseRepository = caseRepository;
            this._lawyerCaseRepository = lawyerCaseRepository;
            this._courtRepository = courtRepository;
            this._lawyerCourtRepository = lawyerCourtRepository;
            this._casePaymentRepository = casePaymentRepository;
            this._clientRepository = clientRepository;
            //this._emailRepository = emailRepository;
            //this._phoneRepository = phoneRepository;
            //Service 
            this._courtService = courtService;
            this._clientService = clientService;
        }
        public async Task<dto.Case> GetByIdAsync(int id)
        {
            return await this._caseRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<dto.Case>> GetByClientIdAsync(int id)
        {
            return await this._caseRepository.GetByClientIdAsync(id);
        }

        public async Task<IEnumerable<dto.CasesCount>> GetCounts(int Id)
        {
            return await _caseRepository.GetCounts(Id);
        }
        public async Task<IEnumerable<dto.Case>> GetCaseAllAsync()
        {
            return await _caseRepository.GetAllAsync();
        }

        public async Task<IEnumerable<dto.Case>> GetAllByLawyerIdAsync(int lawyerId, int page, int pageSize, string searchString = "")
        {
            return await _caseRepository.GetAllByLawyerIdAsync(lawyerId, page, pageSize, searchString);
        }
        public async Task<IEnumerable<dto.Case>> GetAllCloseCasesByLawyerIdAsync(int lawyerId, int page, int pageSize)
        {
            return await _caseRepository.GetAllCloseCasesByLawyerIdAsync(lawyerId, page, pageSize);
        }
        public async Task<IEnumerable<dto.Case>> GetCaseFilter(DateTime caseDateFirst, int Id, int page, int size)
        {
            return await _caseRepository.GetCaseFilter(caseDateFirst,  Id, page, size);
        }
        public async Task<IEnumerable<dto.Client>> GetClients(int clientTypeId, int Id)
        {
            return await _caseRepository.GetClients(clientTypeId, Id);
        }
        public async Task<IEnumerable<dto.Case>> GetByCaseNextDate(DateTime casedate, int Id)
        {
            return await _caseRepository.GetByCaseNextDate(casedate, Id);
        }

        public async Task<IEnumerable<dto.Case>> GetByCasePendingNextDate(DateTime casedate, int Id)
        {
            return await _caseRepository.GetByCasePendingNextDate(casedate, Id);
        }

        public async Task<IEnumerable<dto.DailyCauselistEmailDTO>> GetByCaseNextDate(DateTime casedate)
        {
            return await _caseRepository.GetByCaseNextDate(casedate);
        }
        public async Task<IEnumerable<dto.Case>> GetByCaseCourtId(int lawyerId, int courtId)
        {
            return await _caseRepository.GetByCaseCourtId(lawyerId, courtId);
        }
            public async Task<IEnumerable<dto.Case>> GetCauselistAllAsync()
        {
            
            var cases =  await _caseRepository.GetAllAsync();
            return cases.Where(dailycases => dailycases.CaseNextDate.Value.Date == DateTime.Now.Date);
        }
        public async Task<IEnumerable<dto.Case>> getByLatest(int Id)
        {
            return await _caseRepository.getByLatest(Id);
        }
        public async Task<IEnumerable<dto.Case>> GetByCaseIsSensitive(int Id)
        {
            return await _caseRepository.GetByCaseIsSensitive(Id);
        }

        public async Task<int?> InsertCaseAsync(dto.Case caseInfo)
        {
            try
            {
                if ((!caseInfo.CaseCourtId.HasValue || caseInfo.CaseCourtId.Value <= 0) && !string.IsNullOrEmpty(caseInfo.CaseCourtName))
                {
                    caseInfo.CaseCourtId = await this._courtRepository.InsertAsync(new dto.Court
                    { CourtName = caseInfo.CaseCourtName, LawyerId = caseInfo.LawyerId, CourtCity = null });
                    await _lawyerCourtRepository.InsertAsync(new dto.LawyerCourt { CourtId = caseInfo.CaseCourtId.Value, LawyerId = caseInfo.LawyerId });
                }
                if (caseInfo.CaseStatusId <= 0)
                {
                    caseInfo.CaseStatusId = null;
                }
                if (caseInfo.CaseClientDepartmentId <= 0)
                {
                    caseInfo.CaseClientDepartmentId = null;
                }

                if (caseInfo.CaseClerckId != null && caseInfo.CaseClerckId <= 0)
                {
                    caseInfo.CaseClerckId = null;
                }

                var insertId = await _caseRepository.InsertAsync(caseInfo);
                if (insertId.HasValue)
                {
                    caseInfo.CaseId = insertId.Value;
                    await this._lawyerCaseRepository.InsertAsync(new dto.LawyerCase { CaseId = caseInfo.CaseId, LawyerId = caseInfo.LawyerId, ClerckId = caseInfo.CaseClerckId });
                }
                //insert payment history
                if (insertId.HasValue && insertId.Value > 0 && caseInfo.CaseSettledAmount.HasValue && caseInfo.CaseSettledAmount.Value> 0)
                {
                    //update case payment history
                    var paidAmount = caseInfo.CaseSettledAmount - caseInfo.CaseRemainingAmount;
                    await _casePaymentRepository.InsertAsync(new dto.CasePayment
                    {
                        CaseId = caseInfo.CaseId,
                        CasePaidDate = System.DateTime.UtcNow,
                        CasePaidAmount = paidAmount
                    });                    
                }
                return insertId;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<dto.RepositoryActionResult<dto.Case>> UpdateCaseAsync(dto.Case caseInfo)
        {
            try
            {
                if (caseInfo.CaseStatusId <= 0)
                {
                    caseInfo.CaseStatusId = null;
                }

                if(caseInfo.CaseClientDepartmentId<= 0)
                {
                    caseInfo.CaseClientDepartmentId = null;
                }
                
                var updateResult = await this._caseRepository.UpdateAsync(caseInfo);
                if (updateResult.HasValue && updateResult.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.Case>(null, dto.RepositoryActionStatus.Updated);
                }
                else
                {
                    return new dto.RepositoryActionResult<dto.Case>(null, dto.RepositoryActionStatus.Error);
                }
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Case>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.RepositoryActionResult<dto.CaseChangeCourt>> ChangeCaseCourtAsync(dto.CaseChangeCourt entityToUpdate)
        {
            try
            {
                var updateResult = await this._caseRepository.ChangeCaseCourtAsync(entityToUpdate);
                if (updateResult.HasValue && updateResult.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.CaseChangeCourt>(null, dto.RepositoryActionStatus.Updated);
                }
                else
                {
                    return new dto.RepositoryActionResult<dto.CaseChangeCourt>(null, dto.RepositoryActionStatus.Error);
                }
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.CaseChangeCourt>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<dto.RepositoryActionResult<dto.CaseChangeCourt>> ChangeCaseCourtAsync(int lawyerId , int caseId, dto.CaseChangeCourtSingle entityToUpdate)
        {
            try
            {
                int? courtId = 0;
                if(entityToUpdate.CourtId<= 0)
                {
                    //Create new court                    
                    courtId =  await this._courtService.InsertCourtAsync(new dto.Court
                        {
                            LawyerId = lawyerId,
                            CourtName = entityToUpdate.NewCourtName
                         });
                }
                else
                {
                    courtId = entityToUpdate.CourtId;
                }
                
                var updateResult = await this._caseRepository.ChangeCaseCourtAsync(caseId, courtId.Value);
              
                if (updateResult.HasValue && updateResult.Value > 0)
                {
                    return new dto.RepositoryActionResult<dto.CaseChangeCourt>(null, dto.RepositoryActionStatus.Updated);
                }
                else
                {
                    return new dto.RepositoryActionResult<dto.CaseChangeCourt>(null, dto.RepositoryActionStatus.Error);
                }
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.CaseChangeCourt>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }
        /* 
         
              //Court
                    var court = await this._courtRepository.GetCourtByName(caseImportDto.Court, lawyerId);
                    if(court == null )
                    {
                        caseToInsert.CaseCourtId = await this._courtService.InsertCourtAsync(new dto.Court
                        {
                            LawyerId = lawyerId,
                            CourtName = caseImportDto.Court
                        });
                    }
                    else
                    {
                        caseToInsert.CaseCourtId = court.CourtId;
                    }
             */

        public async Task<dto.RepositoryActionResult<dto.ClientsWithPendingAmounts>> UpdateCaseWithPendingAmountAsync(dto.ClientsWithPendingAmounts entityToUpdate)
        {
            try
            {
                entityToUpdate.CaseRemainingAmount = entityToUpdate.CaseRemainingAmount - entityToUpdate.CaseNextAmount.Value;
                var updateResult = await this._caseRepository.UpdateCaseWithPendingAmountAsync(entityToUpdate);

                if (updateResult.HasValue && updateResult.Value > 0)
                {
                    //update case payment history
                    await _casePaymentRepository.InsertAsync(new dto.CasePayment
                    { CaseId= entityToUpdate.CaseId,
                      CasePaidDate = System.DateTime.UtcNow,
                      CasePaidAmount = entityToUpdate.CaseNextAmount
                    });
                    return new dto.RepositoryActionResult<dto.ClientsWithPendingAmounts>(null, dto.RepositoryActionStatus.Updated);
                }
                else
                {
                    return new dto.RepositoryActionResult<dto.ClientsWithPendingAmounts>(null, dto.RepositoryActionStatus.Error);
                }
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.ClientsWithPendingAmounts>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        public async Task<IEnumerable<dto.Case>> GetAllByDepartmentClientIdAsync(int clientId, int pageNumber, int pageSize, int departmentId = 0)
        {
            return await this._caseRepository.GetAllByDepartmentClientIdAsync(clientId, pageNumber, pageSize, departmentId);
        }


        public async Task<dto.RepositoryActionResult<dto.Case>> DeleteAsync(int id)
        {
            try
            {
                var caseinfo = await _caseRepository.GetByIdAsync(id);
                if (caseinfo != null)
                {
                    await _caseRepository.DeleteAsync(id);
                    return new dto.RepositoryActionResult<dto.Case>(null, dto.RepositoryActionStatus.Deleted);
                }
                return new dto.RepositoryActionResult<dto.Case>(null, dto.RepositoryActionStatus.NotFound);
            }
            catch (Exception ex)
            {
                return new dto.RepositoryActionResult<dto.Case>(null, dto.RepositoryActionStatus.Error, ex);
            }
        }

        #region Case Import and Export 
        public async Task<int?> ImportCaseAsync(int lawyerId, ICollection<dto.CaseInfoImportExportDto>  caseInfoList)
        {
            try
            {
                int? retVal = 0;
                foreach (var caseImportDto in caseInfoList)
                {
                    //
                    var caseToInsert = new dto.Case();
                    caseToInsert.LawyerId = lawyerId;
                    //Court
                    var court = await this._courtRepository.GetCourtByName(caseImportDto.Court, lawyerId);
                    if(court == null )
                    {
                        caseToInsert.CaseCourtId = await this._courtService.InsertCourtAsync(new dto.Court
                        {
                            LawyerId = lawyerId,
                            CourtName = caseImportDto.Court
                        });
                    }
                    else
                    {
                        caseToInsert.CaseCourtId = court.CourtId;
                    }
                    //client
                    //1 CorporateClient
                    //2 PrivateClients
                    int clientTypeId = 0;
                    //int.TryParse(caseImportDto.ClientType, out clientTypeId);
                    
                    //if(clientTypeId <= 0 || clientTypeId > 2)
                    //{
                        if(!string.IsNullOrWhiteSpace(caseImportDto.DepartmentName))
                        {
                            clientTypeId = 1; //CorporateClient
                        }
                        else
                        {
                            clientTypeId = 2; //PrivateClients
                        }
                   //
                    var client = await this._clientRepository.GetclientByPhoneNumberAsync(lawyerId, caseImportDto.ClientPhone1, caseImportDto.ClientPhone2);
                    if(client == null)
                    {
                        client = new dto.Client
                        {
                            ClientName = caseImportDto.ClientName,
                            ClientTypeId = clientTypeId,                         
                            ClientPhone = new dto.Phone { PhoneNumber = caseImportDto.ClientPhone1 },
                            ClientPhone2 = new dto.Phone {  PhoneNumber = caseImportDto.ClientPhone2},
                           LawyerId = lawyerId,                         
                         };
                        caseToInsert.CaseClientId = await this._clientService.InsertClientAsync(client);                                              
                    }
                    else
                    {
                        caseToInsert.CaseClientId = client.ClientId;
                    }

                    //search department 
                    //get department 

                    if (!string.IsNullOrWhiteSpace(caseImportDto.DepartmentName))
                    {

                        var searchDepartment = await _clientService.GetclientDepartmentByPhoneNumberAsync(lawyerId, caseToInsert.CaseClientId.Value, caseImportDto.DepartmentPhone1, caseImportDto.DepartmentPhone2);                        
                        if(searchDepartment!= null && searchDepartment.ClientDepartment.Count> 0)
                        {

                            caseToInsert.CaseClientDepartmentId = searchDepartment.ClientDepartment.FirstOrDefault().ClientDepartmentId;
                        }
                        else
                        {
                            var department = new dto.ClientDepartment
                            {
                                DepartmentContactPerson = caseImportDto.DepartmentContactPerson,
                                DepartmentName = caseImportDto.DepartmentName,
                                DepartmentPhone = caseImportDto.DepartmentPhone1,
                                DepartmentPhone2 = caseImportDto.DepartmentPhone2,
                                ClientId = caseToInsert.CaseClientId.Value,
                            };
                            caseToInsert.CaseClientDepartmentId = await _clientService.InsertClientDepartmentAsync(department);
                        }
                    }
                    DateTime? previousdt = null;
                    DateTime? nextdt = null;
                    DateTime previous1dt;
                    DateTime next1dt;

                    if (caseImportDto.PreviousDate!= null &&  DateTime.TryParse(caseImportDto.PreviousDate,  out previous1dt))
                    {
                        //"YYYY/MM/DD", CultureInfo.InvariantCulture, DateTimeStyles.None,
                        caseToInsert.CasePreviousDate = System.Convert.ToDateTime(previous1dt.ToString("yyyy-MM-dd")); /*dt.GetDateTimeFormats('o').FirstOrDefault();*/
                    }
                    else
                    {
                        caseToInsert.CasePreviousDate = previousdt;
                    }

                    if (caseImportDto.NextDate!= null && DateTime.TryParse(caseImportDto.NextDate, out next1dt))
                    {
                        caseToInsert.CaseNextDate = System.Convert.ToDateTime(next1dt.ToString("yyyy-MM-dd")); /*dt.GetDateTimeFormats('o').FirstOrDefault();*/
                        //caseToInsert.CaseNextDate = ndt;
                    }
                    else
                    {
                        caseToInsert.CaseNextDate = nextdt;
                    }                             
                    caseToInsert.CaseName = caseImportDto.CaseTitle;
                    caseToInsert.CaseProceeding = caseImportDto.Proceedings;
                    caseToInsert.CaseClerckId = null;
                    retVal+=  await InsertCaseAsync(caseToInsert);
                }
                return retVal;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


        #region Search cases with phone number
        public async Task<IEnumerable<dto.CaseInfoSearchDto>> GetAllCasesByPhoneNumberAsync(string phoneNumber, int lawyerId = 0)
        {
            try
            {
                return  await _caseRepository.GetAllCasesByPhoneNumberAsync(phoneNumber, lawyerId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        public async Task<int?> MarkCaseCloseAsync(int caseId)
        {
            try
            {
                return await _caseRepository.MarkCaseCloseAsync(caseId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}


//