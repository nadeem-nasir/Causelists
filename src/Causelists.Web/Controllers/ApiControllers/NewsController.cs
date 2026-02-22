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
using Causelists.Common;
using Microsoft.AspNetCore.Authorization;

namespace Causelists.Web.Controllers.ApiControllers
{
    [Produces("application/json")]
    [Route("api/News")]
    [Authorize]
    public class NewsController : BaseApiController
    {
        private readonly INewsService _newsService;
        const int maxPageSize = 2;
        private readonly UserManager<CauselistsIdentityUser> _userManager;
        public NewsController(INewsService newsService, UserManager<CauselistsIdentityUser> userManager) : base(userManager)
        {
            _newsService = newsService;
            this._userManager = userManager;

        }

        /// <summary>
        /// Get all news
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IEnumerable<dto.News>> Get()
        {
           // var user = await GetCurrentUserAsync();
           // var vt = UserRoles.Lawyers.ToString();
           // var r1 = User.IsInRole(UserRoles.Lawyers.ToString());
           // var r2 = await this._userManager.GetRolesAsync(user);
           //var rrr =  IsCurrentUserLawyer(user);

            return await this._newsService.GetNewsAllAsync();
        }

        /// <summary>
        /// get news by id 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("{id}", Name = "GetNews")]
        public async Task<IActionResult> GetById([FromRoute]int id)
        {
            var item = await this._newsService.GetByIdAsync(id);
            var item1 = item;
            if (item == null)
            {
                return StatusCode(StatusCodes.Status404NotFound);
            }
            return new ObjectResult(item);
        }

        /// <summary>
        /// get news page list 
        /// </summary>
        /// <param name="pageNumber"></param>
        /// <param name="rowsPerPage"></param>
        /// <param name="conditions"></param>
        /// <param name="orderBy"></param>
        /// <param name="parameters"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        
        [HttpGet("{pageNumber}/{rowsPerPage}", Name = "GetNewsPageListAsync")]
        public async Task<IActionResult> GetNewsPageListAsync([FromRoute] int pageNumber , int rowsPerPage , string conditions = null, string orderBy = "NewsTitle ASC", object parameters = null, string fields = null)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                List<string> lstOfFields = new List<string>();

                if (fields != null)
                {
                    lstOfFields = fields.ToLower().Split(',').ToList();
                }

                var result = await this._newsService.GetListPagedAsync(pageNumber, rowsPerPage, conditions, orderBy, parameters);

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
        /// create new news 
        /// </summary>
        /// <param name="news"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] dto.News news )
        {
            
            try
            {
                if (news == null)
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }

                //var news = value.ToObject<dto.News>(); //JsonConvert.DeserializeObject<dto.News>(value);

                var result = await this._newsService.InsertNewsAsync(news);
                if (result.HasValue && result.Value > 0)
                {
                    news.NewsId = result.Value;
                    return CreatedAtRoute("GetNews", new { id = news.NewsId }, news);
                }
                return StatusCode(StatusCodes.Status400BadRequest);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        /// <summary>
        /// delete news 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id}", Name = "DeleteNews")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            try
            {
                var result = await this._newsService.DeleteAsync(id);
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
