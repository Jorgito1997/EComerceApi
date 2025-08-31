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

    public class WarehouseController : BaseController
    {

        /// <summary>
        /// All warehouses
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<WarehouseDto>>> All([FromQuery] AllWarehousesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Get Warehouse inventary
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<InventoryProductDto>>> GetInventory([FromQuery] WarehoseInventoryQuery query)
        {
            return Ok(await Mediator.Send(query));
        }


        /// <summary>
        /// Add or update a warehouse
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
   
        public async Task<ActionResult<WarehouseDto>> AddOrUpdate(AddOrUpdateWarehouseCommand command) {

            return await Mediator.Send(command);
        }



        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] DeleteWarehouseCommand command) {
            await Mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Add movement
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]

        public async Task<ActionResult<InventoryProductDto>> AddMovement(AddWarehouseMovementsCommand command)
        {
            return await Mediator.Send(command);
        }

        /// <summary>
        /// Get Warehouse products from inventary
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<WarehouseProductDto>>> GetProducts([FromQuery] WarehoseProductsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }
    }
}
