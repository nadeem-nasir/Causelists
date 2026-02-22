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
    [Route("api/CorporateDepartmentContact")]
    public class CorporateDepartmentContactController : BaseApiController
    {
        private readonly ICorporateDepartmentContactService _departmentContactService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public CorporateDepartmentContactController(ICorporateDepartmentContactService departmentContactService,
            UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            _departmentContactService = departmentContactService;
            this._userManager = userManager;
        }

        [HttpGet("{id}", Name = "GetCorporateDepartmentContact")]
        public async Task<IActionResult> Get(int id)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            if (!IsCurrentUserCorporateClient(user))
            {
                return StatusCode(StatusCodes.Status401Unauthorized);
            }
            var item = await this._departmentContactService.GetByIdAsync(id);
            return new ObjectResult(item);
        }


        /// <summary>
        /// get Corporate departments
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("Department/{id}", Name = "GetCorporateDepartmentContactByDepartmentId")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._departmentContactService.GetWhereAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }
        /// <summary>
        /// Create a new Corporate department
        /// </summary>
        /// <param name="corporateDepartmentContact"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.CorporateDepartmentContact corporateDepartmentContact)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                //get the client              
                if (corporateDepartmentContact == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var contact = await this._departmentContactService.InsertAsync(corporateDepartmentContact);
                corporateDepartmentContact.CorporateDepartmentContactId = contact.Value;
                return CreatedAtRoute("GetCorporateDepartmentContact", new { id = contact.Value }, corporateDepartmentContact);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// full update the Corporate department
        /// </summary>
        /// <param name="corporateDepartmentContact"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.CorporateDepartmentContact corporateDepartmentContact)
        {
            try
            {
                //get the user?
                if (corporateDepartmentContact == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._departmentContactService.UpdateAsync(corporateDepartmentContact);
                if (result.HasValue && result.Value > 0)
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
    }
}