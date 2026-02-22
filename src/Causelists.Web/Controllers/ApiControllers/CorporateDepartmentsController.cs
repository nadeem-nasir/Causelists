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
    [Route("api/CorporateDepartments")]
    [Authorize]
    public class CorporateDepartmentsController : BaseApiController
    {
        private readonly ICorporateDepartmentService _departmentService;
        private readonly ICorporateDepartmentContactService _departmentContactService;
        private readonly IClientService _clientService;
        private readonly ICaseService _caseService;
        const int maxPageSize = 2;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public CorporateDepartmentsController(ICorporateDepartmentService departmentService,
            ICorporateDepartmentContactService departmentContactService,
            UserManager<CauselistsIdentityUser> userManager,
            IClientService clientService, ICaseService caseService) : base(userManager)
        {
            _departmentService = departmentService;
            _departmentContactService = departmentContactService;
            this._userManager = userManager;
            this._clientService = clientService;
            this._caseService = caseService;
        }

        /// <summary>
        /// Get department, client info and department contacts info
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get()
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
            var item = await this._departmentService.GetAllDepartmentBYClientUserIdAsync(user.Id);
            return new ObjectResult(item);
        }

        /// <summary>
        /// only get the department and client info
        /// </summary>
        /// <returns></returns>
        [HttpGet("Department", Name = "GetDepartment")]
        public async Task<IActionResult> GetDepartment()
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
            var item = await this._departmentService.GetAllDepartmentBYClientUserIdAsync(user.Id);
            return new ObjectResult(item);
        }

        /// <summary>
        /// get Corporate departments
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetCorporateDepartment")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._departmentService.GetByIdAsync(id);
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
        /// <param name="department"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.CorporateDepartment department)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                //get the client              
                if (department == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var client = await this._clientService.GetClientByUserIdAsync(user.Id);
                if (client == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                department.CorporateClientId = client.ClientId;
                var result = await this._departmentService.InsertAsync(department);
                if (result.HasValue && result.Value > 0)
                {
                    department.CorporateDepartmentId = result.Value;
                    foreach (var dep in department.CorporateDepartmentContact)
                    {
                        dep.CorporateDepartmentId = department.CorporateDepartmentId;
                    }
                    var contact = await this._departmentContactService.InsertAsync(department.CorporateDepartmentContact.ToList());
                    return CreatedAtRoute("GetCorporateDepartment", new { id = department.CorporateDepartmentId }, department);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// full update the Corporate department
        /// </summary>
        /// <param name="department"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.CorporateDepartment department)
        {
            try
            {
                //get the user?
                if (department == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._departmentService.MergeAsync(department);

                if (result.Status == dto.RepositoryActionStatus.Updated)
                {
                    return StatusCode(StatusCodes.Status200OK);

                    ////var listContacts = new List<dto.CorporateDepartmentContact>();
                    /////*foreach (var item in department.CorporateDepartmentContact)
                    ////{
                    ////    listContacts.Add(item.)
                    ////}*/
                    ////var resultContacs = await this._departmentContactService.UpdateAsync(department.CorporateDepartmentContact.ToList());
                    ////if (resultContacs.HasValue && resultContacs.Value > 0)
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
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <param name="departmentId"></param>
        /// <returns></returns>
        [HttpGet("{pageNumber}/{pageSize}/{departmentId}", Name = "GetCorporateDepartmentsCasesPageListAsync")]
        public async Task<IActionResult> GetCorporateDepartmentsCasesPageListAsync([FromRoute]int pageNumber, [FromRoute]int pageSize, [FromRoute] int departmentId = 0)
        {
            var user = await GetCurrentUserAsync();     
            try
            {              
                if (!IsCurrentUserCorporateClient(user))
                {
                    return StatusCode(StatusCodes.Status401Unauthorized);
                }
                var client = await this._clientService.GetClientByUserIdAsync(user.Id);
                if (client == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var cases = await this._caseService.GetAllByDepartmentClientIdAsync(client.ClientId, pageNumber, pageSize, departmentId);
                return new ObjectResult(cases);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}

