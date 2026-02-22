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
using Microsoft.AspNetCore.Identity;
using Causelists.Web.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/NewsLettersSubscription")]
    [Authorize]
    public class NewsLetterSubscriptionController : BaseApiController
    {
        private readonly INewsLetterSubscriptionService _newsSubService;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public NewsLetterSubscriptionController(INewsLetterSubscriptionService newsService, UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            _newsSubService = newsService;
            this._userManager = userManager;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.NewsLetterSubscription>> Get() {
            return await this._newsSubService.GetNewsLetterAllAsync(); 

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="news"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.NewsLetterSubscription news)
        {
            //Newtonsoft.Json.Linq.JObject
            //dto.News
            //[FromBody] Newtonsoft.Json.Linq.JObject  value working 
            try
            {
                if (news == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

               

                var result = await this._newsSubService.InsertNewsLetterAsync(news);
                if (result.HasValue && result.Value > 0)
                {
                    news.NewsLetterSubscriptionId = result.Value;
                    return CreatedAtRoute("GetNews", new { id = news.NewsLetterSubscriptionId }, news);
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