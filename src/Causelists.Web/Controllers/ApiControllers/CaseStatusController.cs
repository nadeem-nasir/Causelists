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
    [Route("api/CaseStatus")]
    [Authorize]
    public class CaseStatusController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private  readonly ICaseStatusService _caseStatusService;
        public CaseStatusController(UserManager<CauselistsIdentityUser> userManager,
               ICaseStatusService caseStatusService) : base(userManager)
        {
            this._userManager = userManager;
            this._caseStatusService = caseStatusService;
        }
        /// <summary>
        /// Get CaseStatus
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.CaseStatus>> Get()
        {
            return await this._caseStatusService.GetCaseStatusAllAsync();
        }

        /// <summary>
        /// get case status by id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._caseStatusService.GetByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }
    }
}