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
using Causelists.Web.Filters;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/City")]
    [Authorize]
    public class CityController : BaseApiController
    {
        private readonly ICityService _cityService;
        const int maxPageSize = 2;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public CityController(ICityService cityService , UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            _cityService = cityService;
            this._userManager = userManager;
        }

        /// <summary>
        /// Get all cities
        /// </summary>
        /// <returns></returns>

        [ServiceFilter(typeof(CheckCurrentUserExpiryDateTime))]
        [HttpGet]
        public async Task<IEnumerable<dto.City>> Get()
        {
            return await this._cityService.GetCityAllAsync();
        }

        /// <summary>
        /// Get city by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCity")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._cityService.GetByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// get city page list
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="rowsPerPage"></param>
        /// <param name="conditions"></param>
        /// <param name="orderBy"></param>
        /// <param name="parameters"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        [HttpGet("{pageNumber}/{rowsPerPage}", Name = "GetCityPageListAsync")]
        public async Task<IActionResult> GetCityPageListAsync([FromRoute] int pageNumber , int rowsPerPage , string conditions = null, string orderBy = "CityName ASC", object parameters = null, string fields = null)
        {
            try
            {
                List<string> lstOfFields = new List<string>();

                if (fields != null)
                {
                    lstOfFields = fields.ToLower().Split(',').ToList();
                }

                var result = await this._cityService.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);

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
        /// create a new city
        /// </summary>
        /// <param name="city"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.City city )
        {
            
            try
            {
                if (city == null || !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._cityService.InsertCityAsync(city);
                if (result.HasValue && result.Value > 0)
                {
                    city.CityId = result.Value;
                    return CreatedAtRoute("GetCity", new { id = city.CityId }, city);
                }
                return StatusCode(StatusCodes.Status400BadRequest, "City name already exsit");
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// full update city
        /// </summary>
        /// <param name="city"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.City city)
        {
            try
            {
                if (city == null|| !ModelState.IsValid)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                //var result = await this._cityService.UpdateCityAsync(city);

                //if (result.Status == dto.RepositoryActionStatus.Updated)
                //{
                //    return StatusCode(StatusCodes.Status200OK);
                //}
                // return StatusCode(StatusCodes.Status500InternalServerError);

                return StatusCode(StatusCodes.Status200OK);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// delete a city
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteCity")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                return StatusCode(StatusCodes.Status200OK);
                //var result = await this._cityService.DeleteAsync(id);
                //if (result.Status == dto.RepositoryActionStatus.Deleted)
                //{
                //    return StatusCode(StatusCodes.Status204NoContent);
                //}
                //else if (result.Status == dto.RepositoryActionStatus.NotFound)
                //{
                //    return StatusCode(StatusCodes.Status404NotFound);
                //}
                //return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
