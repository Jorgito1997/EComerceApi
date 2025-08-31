using Application.MainModule.Accounts.Commands;
using Application.MainModule.Accounts.Dtos;
using Application.MainModule.Accounts.Queries;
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
using Application.MainModule.Sales.Queries;
using Application.MainModule.Warehouses.Commands;
using Application.MainModule.Warehouses.Dtos;
using Domain.MainModule.Entities.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{

    public class AccountController : BaseController
    {

        /// <summary>
        /// All accounts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<AccountDto>>> All([FromQuery] AllAccountsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Add or update an account
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
   
        public async Task<ActionResult<AccountDto>> AddOrUpdate(AddOrUpdateAccountCommand command) {

            return await Mediator.Send(command);
        }



        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] DeleteAccountCommand command) {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
