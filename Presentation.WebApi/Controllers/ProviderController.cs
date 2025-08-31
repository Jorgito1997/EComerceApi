using Application.MainModule.Common.Models;
using Application.MainModule.OrderSatuses.Queries.AllServices;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Application.MainModule.Products.Commands;
using Application.MainModule.Products.Dtos;
using Application.MainModule.Products.Queries;
using Application.MainModule.Providers.Dtos;
using Application.MainModule.Roles.Commands.CreateRol;
using Application.MainModule.Roles.Commands.DeleteRole;
using Application.MainModule.Roles.Queries.AllRols;
using Application.MainModule.Roles.Queries.RolPermissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{

    public class ProviderController : BaseController
    {

        /// <summary>
        /// All paginated providers
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<PaginatedStaticList<ProviderDto>>> All([FromQuery] AllPaginatedProvidersQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// All providers
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<ProviderDto>>> GetAll([FromQuery] AllProvidersQuery query)
        {
            return Ok(await Mediator.Send(query));
        }


        /// <summary>
        /// Add or update a provider
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
   
        public async Task<ActionResult<ProviderDto>> AddOrUpdate(AddOrUpdateProviderCommand command) {

            return await Mediator.Send(command);
        }



        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] DeleteProviderCommand command) {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
