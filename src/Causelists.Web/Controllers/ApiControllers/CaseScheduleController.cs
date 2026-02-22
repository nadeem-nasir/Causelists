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
    [Route("api/[controller]")]
    [Authorize]
    public class CaseScheduleController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly ICaseScheduleService _caseScheduleService;
        private readonly ICaseScheduleTypeService _caseScheduleTypeService;
        private readonly IClerckService _clerckService;
        public CaseScheduleController(UserManager<CauselistsIdentityUser> userManager, 
            ICaseScheduleTypeService caseScheduleTypeService , 
            ICaseScheduleService caseScheduleService, IClerckService clerckService) : base(userManager)
        {
            this._userManager = userManager;
            this._caseScheduleService = caseScheduleService;
            this._caseScheduleTypeService = caseScheduleTypeService;
            this._clerckService = clerckService;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.CaseSchedule>> Get()
        {
            return await this._caseScheduleService.GetAllAsync();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("ClientSchedule/{clientId:int}", Name = "GetClientSchedule")]
        public async Task<IActionResult> GetClientSchedule([FromRoute]int clientId)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (user == null || clientId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var item = await this._caseScheduleService.GetAllAsync(lawyerId, clientId);
                //var item2 = await this._caseScheduleService.GetAllByScheduleTypeAsync(1);
                return new ObjectResult(item);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet("CaseScheduleType", Name = "GetCaseScheduleType")]
        public async Task<IEnumerable<dto.CaseScheduleType>> GetCaseScheduleType()
        {
            return await this._caseScheduleTypeService.GetAllAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCaseSchedule")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._caseScheduleService.GetByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="clientDepartmentSchedule"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ICollection<dto.CaseSchedule> clientDepartmentSchedule)
        {
            try
            {
                if (clientDepartmentSchedule == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._caseScheduleService.InsertAsync(clientDepartmentSchedule);
                if (result.HasValue && result.Value > 0)
                {
                    clientDepartmentSchedule.FirstOrDefault().CaseScheduleId = result.Value;
                    return CreatedAtRoute("GetCaseSchedule", new { id = clientDepartmentSchedule.FirstOrDefault().CaseScheduleId }, clientDepartmentSchedule);
                }
                return StatusCode(StatusCodes.Status400BadRequest, "schedule already exsit for this department");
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
        [HttpDelete("{id}", Name = "DeleteCaseSchedule")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._caseScheduleService.DeleteAsync(id);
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
