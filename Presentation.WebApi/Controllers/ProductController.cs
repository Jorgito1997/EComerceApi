using Application.MainModule.Common.Models;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Application.MainModule.Products.Commands;
using Application.MainModule.Products.Dtos;
using Application.MainModule.Products.Queries;
using Application.MainModule.Roles.Commands.CreateRol;
using Application.MainModule.Roles.Commands.DeleteRole;
using Application.MainModule.Roles.Queries.AllRols;
using Application.MainModule.Roles.Queries.RolPermissions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{

    public class ProductController : BaseController
    {

        /// <summary>
        /// All paginated products
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<PaginatedStaticList<ProductDto>>> All([FromQuery] AllPaginatedProductsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// All products
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] AllProductsQuery query)
        {
            return Ok(await Mediator.Send(query));
        }


        /// <summary>
        /// Add or update a product
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
   
        public async Task<ActionResult<ProductDto>> AddOrUpdate(AddOrUpdateProductCommand command) {

            return await Mediator.Send(command);
        }

        /// <summary>
        /// Add or update a product
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]

        public async Task<ActionResult<UpdateProductCountDto>> UpdateCount(UpdateProductCountCommand command)
        {
            return await Mediator.Send(command);
        }

        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] DeleteProductCommand command) {
            await Mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Adjust products price
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]

        public async Task<ActionResult<Unit>> AdjustPrices(AdjustAllProductPriceCommand command)
        {
            return await Mediator.Send(command);
        }


    }
}
