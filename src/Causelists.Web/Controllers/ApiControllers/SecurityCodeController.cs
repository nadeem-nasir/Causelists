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

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/securityCodes")]
    [Authorize]
    public class SecurityCodeController : BaseApiController
    {
        private readonly ISecurityCodeService SecurityCodeService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public SecurityCodeController(ISecurityCodeService SecurityCodeService, UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            this.SecurityCodeService = SecurityCodeService;
            this._userManager = userManager;
        }

        /// <summary>
        /// create new security code 
        /// </summary>
        /// <param name="securityCodeGeneration"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.SecurityCodeGeneration securityCodeGeneration)
        {
            try
            {
                if (securityCodeGeneration.TotalCodeToGenerate <= 0 )
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
                var result = await this.SecurityCodeService.GenerateSecurityCode(securityCodeGeneration.TotalCodeToGenerate, securityCodeGeneration.SecurityCodeTypeId);
                if (result.HasValue && result.Value > 0)
                {
                    return StatusCode(StatusCodes.Status200OK, result.Value);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// get security code with security code 
        /// </summary>
        /// <param name="securityCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]string securityCode)
        {
            if(string.IsNullOrEmpty(securityCode) || securityCode.Length <= 8)
            {
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            var result = await this.SecurityCodeService.ValidateSecurityCode(securityCode);
            return result == true ? StatusCode(StatusCodes.Status200OK) : StatusCode(StatusCodes.Status404NotFound);
        }

        
    }
}
