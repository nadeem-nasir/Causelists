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
using Microsoft.AspNetCore.Authorization;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/Dashboard")]
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IClerckService _clerckService;
        private readonly ICaseService _caseService;
        private readonly IClientService _clientService;
        public DashboardController(UserManager<CauselistsIdentityUser> userManager,
            IClerckService clerckService, ICaseService caseService, IClientService clientService) : base(userManager)
        {
            this._userManager = userManager;
            this._clerckService = clerckService;
            this._caseService = caseService;
            this._clientService = clientService;
        }
      
        /// <summary>
        /// Get cournts for cases 
        /// </summary>
        /// <returns></returns>
        [HttpGet("Count" , Name = "GetCounts")]
        public async Task<IEnumerable<dto.CasesCount>> GetCounts()
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            
            var counts = await this._caseService.GetCounts(lawyerId);           
            return counts;
        }
        
        /// <summary>
        /// get clients with pending amout in dashboard
        /// </summary>
        /// <returns></returns>
        [HttpGet("ClientsWithPendingAmount", Name = "GetAllClientsWithPendingAmounts")]
        public async Task<IEnumerable<dto.ClientsWithPendingAmounts>> GetAllClientsWithPendingAmounts()
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            
            var clients = await this._clientService.GetClientsWithPendingAmounts(lawyerId);
            return clients;
        }
        /// <summary>
        /// Get cases by case next date 
        /// </summary>
        /// <param name="caseNextDate"></param>
        /// <returns></returns>
        [HttpGet("{CaseNextDate:datetime}", Name = "GetByCaseNextDate")]
        public async Task<IEnumerable<dto.Case>> GetByCaseNextDate([FromRoute]DateTime caseNextDate)
        {           
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            
            try
            {          
                return await this._caseService.GetByCaseNextDate(caseNextDate, lawyerId);
            }
            catch (Exception )
            {               
               // System.Diagnostics.Debug.Write(ex);
               // return StatusCode(StatusCodes.Status500InternalServerError, );
                return null;
            }           
        }
        /// <summary>
        /// get all sensitive case 
        /// </summary>
        /// <returns></returns>
        //[Route("sensitive")]
        [HttpGet("Sensitive", Name = "GetByCaseIsSensitive")]
        public async Task<IEnumerable<dto.Case>> GetByCaseIsSensitive()
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();

            
            return await this._caseService.GetByCaseIsSensitive(lawyerId);
        }
        
        /// <summary>
        /// Get latest or new cases 
        /// </summary>
        /// <returns></returns>
        [HttpGet("Latest", Name = "GetByLatest")]
        public async Task<IEnumerable<dto.Case>> GetByLatest()
        {
            var user = await GetCurrentUserAsync();
            return await this._caseService.getByLatest(user.Id);
        }

        /// <summary>
        /// Get cases with date filter 
        /// </summary>
        /// <param name="caseDateFirst"></param>
        /// <param name="page"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        [HttpGet("Casefilter", Name = "GetCaseFilter")]
        public async Task<IEnumerable<dto.Case>> GetCaseFilter(DateTime caseDateFirst, int page, int size)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            
            return await this._caseService.GetCaseFilter(caseDateFirst, lawyerId, page, size);
        }

        /// <summary>
        /// get clients 
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <returns></returns>
        [HttpGet("{ClientTypeId:int}", Name = "GetClients")]
        public async Task<IEnumerable<dto.Client>> GetClients(int clientTypeId)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();

           
            return await this._caseService.GetClients(clientTypeId, lawyerId);
        }
        /// <summary>
        /// Get cause list for dashboard 
        /// </summary>
        /// <param name="causelist"></param>
        /// <returns></returns>
       
        [HttpGet("Causelist", Name = "GetCauseListDashboard")]
        public async Task<IEnumerable<dto.Case>> GetCauseListDashboard(string causelist)
        {
            return await this._caseService.GetCauselistAllAsync();
        }
    }
}