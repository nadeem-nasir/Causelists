using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Routing;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;
using System.IO;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Causelists.Web.Helpers;
using OfficeOpenXml;
using Causelists.Web.Emails;
namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/Case")]
    [Authorize]
    public class CaseController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IClerckService _clerckService;
        private readonly ICaseService _caseService;
        private readonly ICaseHearingHistoryService _caseHearingHistoryService;
        private readonly ICourtService _courtService;
        private readonly IClientService _clientService;
        private readonly IEmailSender _emailSender;
        private readonly IPushNotifications _pushNotifications;
        private readonly ICaseScheduleService _caseScheduleService;
        public CaseController(UserManager<CauselistsIdentityUser> userManager,
            IClerckService clerckService, ICaseService caseService,
            ICaseHearingHistoryService caseHearingHistoryService,
            ICourtService courtService,
            IClientService clientService, IEmailSender emailSender, IPushNotifications pushNotifications, ICaseScheduleService caseScheduleService ) : base(userManager)
        {
            this._userManager = userManager;
            this._clerckService = clerckService;
            this._caseService = caseService;
            this._caseHearingHistoryService = caseHearingHistoryService;
            this._courtService = courtService;
            this._clientService = clientService;
            this._emailSender = emailSender;
            this._pushNotifications = pushNotifications;
            this._caseScheduleService = caseScheduleService;

        }

        /// <summary>
        /// Get cases wit case Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCase")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            //_pushNotifications.SendSingleAsync();

            var item = await this._caseService.GetByIdAsync(id);

            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// search cases with phone number 
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <returns></returns>
        
        [HttpGet("GetCaseByPhoneNumber/{phoneNumber}", Name = "GetCaseByPhoneNumber")]
        public async Task<IActionResult> GetCaseByPhoneNumber([FromRoute]string phoneNumber)
        {
            
           // var user = await GetCurrentUserAsync();
           
            int lawyerId = GetCurrentUserLawyerId();
            if(string.IsNullOrEmpty(phoneNumber))
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            try
            {
                
                var item = await this._caseService.GetAllCasesByPhoneNumberAsync(phoneNumber.Trim(), lawyerId);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// get cases according to case court id
        /// </summary>
        /// <param name="courtId"></param>
        /// <returns></returns>
        [HttpGet("Court/{courtId:int}", Name = "GetCaseByCourtId")]
        public async Task<IActionResult> GetCaseByCourtId([FromRoute]int courtId)
        {

            //var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                
                var item = await this._caseService.GetByCaseCourtId(lawyerId, courtId);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Get all clients thouse have pending amount 
        /// </summary>
        /// <returns></returns>
        [HttpGet("Client", Name = "GetClientsWithPendingAmounts")]
        public async Task<IActionResult> GetClientsWithPendingAmounts()
        {
           
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                
                var item = await this._clientService.GetClientsWithPendingAmounts(lawyerId);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Get case page list 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="searchString"></param>
        /// <returns></returns>

        [HttpGet("{pageNumber}/{pageSize}/{searchString?}", Name = "GetCasePageListAsync")]
        public async Task<IActionResult> Get([FromRoute]int pageNumber, [FromRoute]int pageSize, [FromRoute] string searchString = "")
        {          
            int lawyerId = GetCurrentUserLawyerId();
            try
            {               
                var item = await this._caseService.GetAllByLawyerIdAsync(lawyerId, pageNumber, pageSize, searchString);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [HttpGet("CaseCloseList/{pageNumber}/{pageSize}", Name = "GetCloseCasePageListAsync")]
        public async Task<IActionResult> GetCloseCasePageListAsync([FromRoute]int pageNumber, [FromRoute]int pageSize)
        {           
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                var item = await this._caseService.GetAllCloseCasesByLawyerIdAsync(lawyerId, pageNumber, pageSize);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// get cuase list
        /// </summary>
        /// <returns></returns>

        [HttpGet("Causelist/{CaseNextDate:datetime}", Name = "GetCauseList")]
        public async Task<IActionResult> GetCauseList([FromRoute] DateTime? caseNextDate)
        {
            //var user = await GetCurrentUserAsync();
            //var t = await this._caseService.GetByCaseNextDate(System.DateTime.UtcNow);
            //await _emailSender.SendDailyCauseListEmail("m.nadeem.nasir@gmail.com", "Nadeem" , t.FirstOrDefault().CaseInfo);

            int lawyerId = GetCurrentUserLawyerId();
            if (!caseNextDate.HasValue)
            {
                caseNextDate = System.DateTime.UtcNow.Date;
            }
            try
            {
                
                var item = await this._caseService.GetByCaseNextDate(caseNextDate.Value, lawyerId);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("CasePendingNextDate/{CaseNextDate:datetime}", Name = "CasePendingNextDate")]
        public async Task<IActionResult> GetCasePendingNextDate([FromRoute] DateTime? caseNextDate)
        {           
            int lawyerId = GetCurrentUserLawyerId();
            if (!caseNextDate.HasValue)
            {
                caseNextDate = System.DateTime.UtcNow.Date;
            }
            try
            {
                var item = await this._caseService.GetByCasePendingNextDate(caseNextDate.Value, lawyerId);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Create a new case 
        /// </summary>
        /// <param name="caseinfo"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.Case caseinfo)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (caseinfo == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                caseinfo.LawyerId = GetCurrentUserLawyerId();
                
                //if no court then set it to null 
                if(caseinfo.CaseCourtId<= 0 &&  caseinfo.CaseCourtName == "no selection")
                {
                    caseinfo.CaseCourtName = "";

                }
                var result = await this._caseService.InsertCaseAsync(caseinfo);
                if (result.HasValue && result.Value > 0)
                {
                    caseinfo.CaseId = result.Value;
                    return CreatedAtRoute("GetCase", new { id = caseinfo.CaseId }, caseinfo);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="caseInfoFile"></param>
        /// <returns></returns>
        [HttpPost("UploadCase", Name = "UploadCase")]
        public async Task<IActionResult> UploadCase([FromForm]ICollection<IFormFile> caseInfoFile)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (caseInfoFile == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                if (caseInfoFile.Count > 0)
                {
                    var caseImportFileInfo = caseInfoFile.FirstOrDefault();
                    var fileName = ContentDispositionHeaderValue.Parse(caseImportFileInfo.ContentDisposition).FileName.Trim('"');
                    var fileExtenshion = fileName.Split('.').LastOrDefault();                                       
                    ISheet sheet;
                    using (var memoryStream = new MemoryStream())
                    {
                        await caseImportFileInfo.CopyToAsync(memoryStream);
                        memoryStream.Position = 0;
                        if (fileExtenshion == ".csv")
                        {
                            return StatusCode(StatusCodes.Status400BadRequest, ".csv file is not supported");
                        }
                        if (fileExtenshion == ".xls")
                        {
                            HSSFWorkbook hssfwb = new HSSFWorkbook(memoryStream); //This will read the Excel 97-2000 formats  
                            sheet = hssfwb.GetSheetAt(0);
                        }
                        else
                        {
                            XSSFWorkbook hssfwb1 = new XSSFWorkbook(memoryStream); //This will read 2007 Excel format  
                            sheet = hssfwb1.GetSheetAt(0); //get first sheet from workbook   
                        }
                        if(sheet!= null )
                        {
                            var importDto = sheet.ConvertSheetToObjects();
                            var validatePhone = importDto.Where(p => string.IsNullOrWhiteSpace(p.DepartmentPhone1));
                            if(validatePhone.Count()> 0)
                            {
                                return StatusCode(StatusCodes.Status400BadRequest, "Client phone number is missing");
                            }
                            if(importDto != null && importDto.Count> 0)
                            {
                                var result =  await _caseService.ImportCaseAsync(lawyerId, importDto);
                                if(result.HasValue && result.Value> 0)
                                {
                                    return StatusCode(StatusCodes.Status200OK);
                                }
                                return StatusCode(StatusCodes.Status400BadRequest);
                            }
                            return StatusCode(StatusCodes.Status400BadRequest);
                        }
                    }                  
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// update the case 
        /// </summary>
        /// <param name="caseinfo"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.Case caseinfo)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (caseinfo == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                if (caseinfo.CaseCourtId <= 0 && caseinfo.CaseCourtName == "no selection")
                {
                    caseinfo.CaseCourtName = "";

                }
                var result = await this._caseService.UpdateCaseAsync(caseinfo);

                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// change case court
        /// </summary>
        /// <param name="caseChangeCourtRequest"></param>
        /// <returns></returns>
        [HttpPut("Court", Name = "PutChangeCourt")]
        public async Task<IActionResult> PutChangeCourt([FromBody] dto.CaseChangeCourt caseChangeCourtRequest)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (caseChangeCourtRequest == null
                    || user == null
                    || caseChangeCourtRequest.CurrentSelectedCourt.CourtId <= 0
                    || caseChangeCourtRequest.NewSelectedCourt.CourtId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                var result = await this._caseService.ChangeCaseCourtAsync(caseChangeCourtRequest);
                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPut("Court/{caseId:int}", Name = "PutChangeCourtSingle")]
        public async Task<IActionResult> PutChangeCourtSingle([FromRoute]int caseId, [FromBody] dto.CaseChangeCourtSingle caseChangeCourtRequest)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (caseChangeCourtRequest == null  || user == null || caseId<= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                int lawyerId = GetCurrentUserLawyerId();
                
                var result = await this._caseService.ChangeCaseCourtAsync(lawyerId,caseId, caseChangeCourtRequest);
                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }



        /// <summary>
        /// create new case hearing
        /// </summary>
        /// <param name="caseId"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        [HttpPatch("PatchCaseHearing/{caseId:int}")]
        public async Task<IActionResult> PatchCaseHearing([FromRoute]int caseId, [FromBody]JsonPatchDocument<dto.Case> patchDocument)
        {
            try
            {
                if (patchDocument == null || caseId <= 0)
                {
                    return BadRequest();
                }
                var caseInfoFromDb = await this._caseService.GetByIdAsync(caseId);
                if (caseInfoFromDb == null)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                string courtName = "";
                if (caseInfoFromDb.CaseCourtId.HasValue)
                {
                    var courtinfo = await this._courtService.GetByIdAsync(caseInfoFromDb.CaseCourtId.Value);
                    courtName = courtinfo?.CourtName;
                }
                var caseHistory = await _caseHearingHistoryService.InsertCaseHearingHistoryAsync(new dto.CaseHearingHistory
                {
                    CaseId = caseId,
                    CaseCourtName = courtName,
                    CaseHearingDate = caseInfoFromDb.CaseNextDate,
                    CaseProceeding = caseInfoFromDb.CaseProceeding
                });
                caseInfoFromDb.CasePreviousDate = caseInfoFromDb.CaseNextDate;
                patchDocument.ApplyTo(caseInfoFromDb);
                var result = await this._caseService.UpdateCaseAsync(caseInfoFromDb);
                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return new ObjectResult(caseInfoFromDb);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// create new payment installment for a case 
        /// </summary>
        /// <param name="clientsWithPendingAmounts"></param>
        /// <returns></returns>
        [HttpPut("Client", Name = "PutClientsWithPendingAmounts")]
        public async Task<IActionResult> PutClientsWithPendingAmounts([FromBody] dto.ClientsWithPendingAmounts clientsWithPendingAmounts)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (user == null
                    || clientsWithPendingAmounts == null
                    || clientsWithPendingAmounts.CaseId <= 0
                    || !clientsWithPendingAmounts.CaseNextAmount.HasValue
                    || clientsWithPendingAmounts.CaseNextAmount.Value <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._caseService.UpdateCaseWithPendingAmountAsync(clientsWithPendingAmounts);
                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="caseId"></param>
        /// <returns></returns>
        [HttpPut("MarkCaseClose/{caseId:int}", Name = "MarkCaseClose")]
       public async Task<IActionResult> MarkCaseClose([FromRoute] int caseId)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (caseId <= 0  || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._caseService.MarkCaseCloseAsync(caseId);
                if (result.HasValue && result.Value > 0 )
                {
                    return StatusCode(StatusCodes.Status200OK);
                }
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteCase")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._caseService.DeleteAsync(id);
                if (result.Status == dto.RepositoryActionStatus.Deleted)
                {
                    return StatusCode(StatusCodes.Status204NoContent);
                }
                else if (result.Status == dto.RepositoryActionStatus.NotFound)
                {
                    return StatusCode(StatusCodes.Status404NotFound);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #region Send Case status email 
        
        [HttpGet("NotificationByClient/{clientId:int}", Name = "GetCaseByClientId")]
        public async Task<IActionResult> GetCaseByClientId([FromRoute]int clientId)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (user == null || clientId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var model = await this._caseService.GetByClientIdAsync(clientId);
                if(model!= null && model.Count() > 0)
                {
                    await this._emailSender.NotifyCaseStatus(model.ToList());
                }
                return StatusCode(StatusCodes.Status200OK);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpGet("NotificationByDepartment/{departmentId:int}", Name = "GetCaseByDepartmentId")]
        public async Task<IActionResult> GetCaseByDepartmentId([FromRoute]int departmentId)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (user == null || departmentId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var model =  this._caseScheduleService.SentAllCasesByDepartmentId(departmentId);
                if (model != null && model.Count() > 0)
                {
                    await this._emailSender.SendCaseScheduleEmail(model.FirstOrDefault().DepartmentEmail, model.FirstOrDefault().DepartmentContactPerson, model.FirstOrDefault());
                }
                return StatusCode(StatusCodes.Status200OK);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [HttpGet("NotificationByCase/{caseId:int}", Name = "GetCaseById")]
        public async Task<IActionResult> GetCaseBycaseId([FromRoute]int caseId)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (user == null || caseId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var item = await this._caseService.GetByIdAsync(caseId);
                if (item != null)
                {
                    var model = new List<dto.Case>();
                    model.Add(item);
                    if (model != null && model.Count() > 0)
                    {
                        await this._emailSender.NotifyCaseStatus(model.ToList());
                    }
                }
                return StatusCode(StatusCodes.Status200OK);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        #endregion
    }
}



/* 
 * http://www.c-sharpcorner.com/UploadFile/528a80/how-to-create-push-notifications-using-google-cloud-messagi/
 
     */


//IRow headerRow = sheet.GetRow(0); //Get Header Row
//int cellCount = headerRow.LastCellNum;
//for (int j = 0; j < cellCount; j++)
//{
//    NPOI.SS.UserModel.ICell cell = headerRow.GetCell(j);
//    if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
//    //sb.Append("<th>" + cell.ToString() + "</th>");
//    //insert into class object 
//}
//for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++) //Read Excel File
//{
//    IRow row = sheet.GetRow(i);
//    if (row == null) continue;
//    if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
//    for (int j = row.FirstCellNum; j < cellCount; j++)
//    {
//        if (row.GetCell(j) != null)
//        {
//            row.GetCell
//            //https://social.msdn.microsoft.com/Forums/en-US/c919c97c-16a8-4e6a-969f-465025a50583/readinggetting-column-headers-from-excel-in-c?forum=exceldev
//            //https://stackoverflow.com/questions/20548039/retrieve-column-by-header-name
//        }
//    }
//}





//using (var memoryStream = new MemoryStream())
//{
//    await caseImportFileInfo.CopyToAsync(memoryStream);
//    memoryStream.Position = 0;
//    using (var excelPackage = new ExcelPackage(memoryStream))
//    {
//        var worksheet = excelPackage.Workbook.Worksheets[0];
//        if (worksheet == null)
//        {

//        }
//        var newcollection = worksheet.ConvertSheetToObjects<dto.CaseInfoImportExportDto>();
//    }
//}

//if(user!= null )
//{
//    if (IsCurrentUserClerk(user))
//    {
//        var clerk = await _clerckService.GetClerckByIdentityUserId(user.Id);
//        if (clerk != null && clerk.LawyerId.HasValue)
//        {
//            lawyerId = clerk.LawyerId.Value;
//       }
//    }
//    else //lawyers 
//    {
//        lawyerId = user.Id;
//    }
//}