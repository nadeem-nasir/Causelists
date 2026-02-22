//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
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
    [Route("api/Client")]
    [Authorize]
    public class ClientController : BaseApiController
    {
        private readonly IClientService _clientService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private IEmailService _iemailService;
        private IAddressService _iaddressServerice;
        private IPhoneService _iphoneService;
        private readonly IClerckService _clerckService;

        const int maxPageSize = 2;
        public ClientController(IClientService clientService, UserManager<CauselistsIdentityUser> userManager, IEmailService iEmailService,
            IAddressService iAddressService, IPhoneService iphoneService,
            IClerckService clerckService) : base(userManager)
        {
            _clientService = clientService;
            this._userManager = userManager;
            this._iemailService = iEmailService;
            this._iaddressServerice = iAddressService;
            this._iphoneService = iphoneService;
            this._clerckService = clerckService;
        }

        /// <summary>
        /// Get all client
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.Client>> Get( )
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();          
                

                return await this._clientService.GetClientAllAsync(lawyerId);
        }

        /// <summary>
        /// get clients by client type id 
        /// </summary>
        /// <param name="clientTypeId"></param>
        /// <returns></returns>
        [HttpGet("ClientType/{clientTypeId:int}", Name = "GetByClientTypeId")]
        public async Task<IActionResult> GetByClientTypeId([FromRoute]int clientTypeId)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (clientTypeId <= 0 || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                

                var item = await this._clientService.GetAllAsync(clientTypeId, lawyerId);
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
            //return await this._clientService.GetClientAllAsync();
        }

        /// <summary>
        /// get all client department
        /// </summary>
        /// <param name="clientId"></param>
        /// <returns></returns>
        [HttpGet("ClientDepartment/{clientId:int}", Name = "GetClientDepartmentByClientId")]
        public async Task<IActionResult> GetClientDepartmentByClientId([FromRoute]int clientId)
        {
            var user = await GetCurrentUserAsync();

            try
            {
                var item = await this._clientService.GetClientDepartmentByClientIdAsync(clientId);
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
            //return await this._clientService.GetClientAllAsync();
        }
        // getClientDepartmentByClientId
        /// <summary>
        /// get client by id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id:int}", Name = "GetClient")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._clientService.GetClientByIdAsync(id);
            //var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// get client page list
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>

        [HttpGet("{pageNumber}/{pageSize}", Name = "GetClientPageListAsync")]
        public async Task<IActionResult> GetClientPageListAsync([FromRoute]int pageNumber, [FromRoute]int pageSize)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                int lawyerId = GetCurrentUserLawyerId();
                
                var result = await this._clientService.GetListPagedAsync(lawyerId, pageNumber, pageSize);               
                return new ObjectResult(result);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        /// <summary>
        /// create a new client
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.Client client)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (client == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                client.LawyerId = GetCurrentUserLawyerId();
                
                var result = await this._clientService.InsertClientAsync(client);
                if (result.HasValue && result.Value > 0)
                {
                    client.ClientId = result.Value;
                    return CreatedAtRoute("GetClient", new { id = client.ClientId }, client);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// Create new department for a client
        /// </summary>
        /// <param name="clientDepartment"></param>
        /// <returns></returns>
        [HttpPost("ClientDepartment", Name = "CreateClientDepartment")]
        public async Task<IActionResult> CreateClientDepartment([FromBody] dto.ClientDepartment clientDepartment)
        {
            var user = await GetCurrentUserAsync();
            try
            {
                if (clientDepartment == null || user == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._clientService.InsertClientDepartmentAsync(clientDepartment);
                if (result.HasValue && result.Value > 0)
                {
                    clientDepartment.ClientDepartmentId = result.Value;
                    return CreatedAtRoute("GetClient", new { id = clientDepartment.ClientDepartmentId }, clientDepartment);
                }                
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
        
        /// <summary>
        /// full update the client
        /// </summary>
        /// <param name="client"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] dto.Client client)
        {
            try
            {
                if (client == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this._clientService.UpdateClientAsync(client);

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
        /// delete the client
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteClient")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._clientService.DeleteClientAsync(id);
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
