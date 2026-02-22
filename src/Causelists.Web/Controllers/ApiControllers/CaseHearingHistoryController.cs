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

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/CaseHearingHistory")]
    [Authorize]
    public class CaseHearingHistoryController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        //private readonly IClerckService _clerckService;
        private readonly ICaseService _caseService;
        private readonly ICaseHearingHistoryService _caseHearingHistoryService;
        //private readonly ICourtService _courtService;
        //private readonly IClientService _clientService;

        public CaseHearingHistoryController(UserManager<CauselistsIdentityUser> userManager,
            ICaseHearingHistoryService caseHearingHistoryService,
            ICaseService caseService) :base(userManager)
        {
            this._userManager = userManager;
            //this._clerckService = clerckService;
            this._caseService = caseService;
            this._caseHearingHistoryService = caseHearingHistoryService;
            //this._courtService = courtService;
            //this._clientService = clientService;
        }

        /// <summary>
        /// Get all history
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.CaseHearingHistory>> Get()
        {
            return  await this._caseHearingHistoryService.GetCaseHearingHistoryAllAsync();
        }


        /// <summary>
        /// get specific case history
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCaseHistory")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._caseHearingHistoryService.GetByIdAsync(id);
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// get case history page list
        /// </summary>
        /// <param name="caseId"></param>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        [HttpGet("{caseId}/{pageNumber}/{pageSize}", Name = "GetCaseHistoryPageListAsync")]
        public async Task<IActionResult> GetCaseHistoryPageListAsync([FromRoute]int caseId, [FromRoute]int pageNumber, [FromRoute]int pageSize)
        {
            try
            {         
                /* test for commit
                 * */
                var result = await this._caseHearingHistoryService.GetListPagedAsync(caseId, pageNumber, pageSize);
                if (result == null)
                {
                    // 404 -  doesn't exist
                    StatusCode(StatusCodes.Status404NotFound);
                }
                return new ObjectResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// create a new case history
        /// </summary>
        /// <param name="caseHearingHistory"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.CaseHearingHistory caseHearingHistory)
        {
            try
            {
                if (caseHearingHistory == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._caseHearingHistoryService.InsertCaseHearingHistoryAsync(caseHearingHistory);
                if (result.HasValue && result.Value > 0)
                {
                    caseHearingHistory.CaseHearingId = result.Value;
                    return CreatedAtRoute("GetCaseHistory", new { id = caseHearingHistory.CaseHearingId }, caseHearingHistory);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// update case history
        /// </summary>
        /// <param name="caseHearingHistory"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.CaseHearingHistory caseHearingHistory)
        {
            try
            {
                if (caseHearingHistory == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._caseHearingHistoryService.UpdateCaseHearingHistoryAsync(caseHearingHistory);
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
        /// delete a case history
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteCaseHistory")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._caseHearingHistoryService.DeleteAsync(id);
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
    }
}