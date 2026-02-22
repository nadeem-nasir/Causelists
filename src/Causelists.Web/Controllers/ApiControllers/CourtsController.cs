using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;

using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/Courts")]
    [Authorize]
    public class CourtsController : BaseApiController
    {
        private readonly UserManager<CauselistsIdentityUser> _userManager;

        private readonly ICourtService _courtService;
        private readonly IClerckService _clerckService;
        const int maxPageSize = 2;
        public CourtsController(ICourtService courtService, UserManager<CauselistsIdentityUser> userManager,
            IClerckService clerckService) : base(userManager)
        {
            _courtService = courtService;
            this._userManager = userManager;
            this._clerckService = clerckService;
        }

        /// <summary>
        /// Get all courts
        /// </summary>
        /// <returns></returns>
        
        [HttpGet("{pageNumber}/{pageSize}", Name = "GetCourtsPageListAsync")]
        public async Task<IActionResult> Get([FromRoute]int pageNumber, [FromRoute]int pageSize)
        {
            
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            List<dto.Court > retValue = new List<dto.Court>();
            retValue.Add(new dto.Court { CourtName = "no selection", CourtId = 0 });
            try
            {
                if (user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var item = await this._courtService.GetCourtsAllAsync(lawyerId, pageNumber, pageSize);
                if(item!= null )
                {
                    retValue.AddRange(item);

                }
                return new ObjectResult(retValue);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// search court by name 
        /// </summary>
        /// <param name="courtName"></param>
        /// <returns></returns>
        [HttpGet("{courtName:regex(^[[a-zA-Z0-9_-]]*$)}")]
        public async Task<IActionResult> SearchCourt([FromRoute] string courtName)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (courtName == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                var result = await this._courtService.SearchCourt(courtName, lawyerId);
                return new ObjectResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
            //return await this._courtService.GetCourtsAllAsync();
        }

        /// <summary>
        /// get court by id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("GetCourts/{id:int}", Name = "GetCourts")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._courtService.GetByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }


        
        /// <summary>
        /// Create a new court
        /// </summary>
        /// <param name="court"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.Court court)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (court == null || user == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                court.LawyerId = GetCurrentUserLawyerId();
                
                var result = await this._courtService.InsertCourtAsync(court);
                if (result.HasValue && result.Value > 0)
                {
                    court.CourtId = result.Value;
                    return CreatedAtRoute("GetCourts", new { id = court.CourtId }, court);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception ex )
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
        /// <summary>
        /// full update the court 
        /// </summary>
        /// <param name="court"></param>
        /// <returns></returns>

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.Court court)
        {
            try
            {
                if (court == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._courtService.UpdateCourtAsync(court);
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
        /// delete the court 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteCourt")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._courtService.DeleteAsync(id);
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
