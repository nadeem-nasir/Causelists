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
    [Route("api/ToDoList")]
    [Authorize]
    public class ToDoListController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IToDoListService _toDoListService;
        private readonly IClerckService _clerckService;
        public ToDoListController(UserManager<CauselistsIdentityUser> userManager,
            IToDoListService toDoListService,
             IClerckService clerckService) : base(userManager)
        {
            this._userManager = userManager;
            this._toDoListService = toDoListService;
            this._clerckService = clerckService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.ToDoList>> Get()
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            
            return await this._toDoListService.GetToDoListByLawyerId(lawyerId);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetDoList")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._toDoListService.GetByIdAsync(id);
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
        /// <param name="pageNumber"></param>
        /// <param name="rowsPerPage"></param>
        /// <param name="conditions"></param>
        /// <param name="orderBy"></param>
        /// <param name="parameters"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        [HttpGet("{pageNumber}/{rowsPerPage}", Name = "GetDoListPageListAsync")]
        public async Task<IActionResult> GetDoListPageListAsync([FromRoute] int pageNumber, int rowsPerPage, string conditions = null, string orderBy = " ToDoListName ASC", object parameters = null, string fields = null)
        {
            try
            {
                List<string> lstOfFields = new List<string>();

                if (fields != null)
                {
                    lstOfFields = fields.ToLower().Split(',').ToList();
                }

                var result = await this._toDoListService.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);

                if (result == null)
                {
                    // 404 - expenseGroup doesn't exist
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
        /// 
        /// </summary>
        /// <param name="toDoList"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.ToDoList toDoList)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (toDoList == null || user == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                toDoList.LawyerId = GetCurrentUserLawyerId();
                
                var result = await this._toDoListService.InsertToDoListAsync(toDoList);
                if (result.HasValue && result.Value > 0)
                {
                    toDoList.ToDoListId = result.Value;
                    return CreatedAtRoute("GetDoList", new { id = toDoList.ToDoListId }, toDoList);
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
        /// <param name="toDoList"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.ToDoList toDoList)
        {
            try
            {
                if (toDoList == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._toDoListService.UpdateToDoListAsync(toDoList);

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
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteToDoList")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._toDoListService.DeleteAsync(id);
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