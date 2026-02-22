using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Causelists.Models;
using Causelists.Common.AppSettings;
using Microsoft.Extensions.Options;
using Causelists.Service.Interfaces;
using dto = Causelists.Common.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/organizations")]
    [Authorize]
    public class OrganizationController : BaseApiController
    {
        private readonly IOrganizationService organizationService;
        private readonly IOrganizationLawyerService _organizationLawyerService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        private readonly IClerckService _clerckService;

        public OrganizationController(IOrganizationService organizationService, UserManager<CauselistsIdentityUser> userManager,
            IOrganizationLawyerService organizationLawyerService,
              IClerckService clerckService) : base(userManager)
        {
            this.organizationService = organizationService;
            this._userManager = userManager;
            this._organizationLawyerService = organizationLawyerService;
            this._clerckService = clerckService;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.Organization>> Get()
        {
            return await this.organizationService.GetAllAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetOrganizations")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this.organizationService.GetByIdAsync(id);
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
        /// <param name="organization"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.Organization organization)
        {
            try
            {
                if (organization == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this.organizationService.InsertAsync(organization);
                if (result.HasValue && result.Value > 0)
                {
                    organization.OrganizationId = result.Value;
                    return CreatedAtRoute("GetOrganizations", new { id = organization.OrganizationId }, organization);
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
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteOrganizations")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this.organizationService.DeleteAsync(id);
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

        /// <summary>
        /// Join the Organization
        /// </summary>
        /// <param name="organizationLawyer"></param>
        /// <returns></returns>

        [HttpPut("JoinOrganization", Name = "JoinOrganization")]
        public async Task<IActionResult> Put([FromBody] dto.OrganizationLawyer organizationLawyer)
        {
            var user = await GetCurrentUserAsync();
            int lawyerId = GetCurrentUserLawyerId();
            try
            {
                if (user == null || organizationLawyer.OrganizationId <= 0)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                
                organizationLawyer.LawyerId = lawyerId;
                var result = await this._organizationLawyerService.InsertOrganizationLawyerAsync(organizationLawyer);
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

//add support for versions
/* 
 HttpPost]
public string PostAlbum(JObject jsonData)
{
    dynamic json = jsonData;
    JObject jalbum = json.Album;
    JObject juser = json.User;
    string token = json.UserToken;

    var album = jalbum.ToObject<Album>();
    var user = juser.ToObject<User>();

    return String.Format("{0} {1} {2}", album.AlbumName, user.Name, token);
}
    */
