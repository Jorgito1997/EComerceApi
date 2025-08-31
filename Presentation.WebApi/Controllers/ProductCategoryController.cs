using Application.MainModule.Common.Models;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Application.MainModule.Products.Commands;
using Application.MainModule.Products.Dtos;
using Application.MainModule.Products.Queries;
using Application.MainModule.Roles.Commands.CreateRol;
using Application.MainModule.Roles.Commands.DeleteRole;
using Application.MainModule.Roles.Queries.AllRols;
using Application.MainModule.Roles.Queries.RolPermissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{

    public class ProductCategoryController : BaseController
    {

        /// <summary>
        /// All products categories
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<ProductCategoryDto>>> All([FromQuery] AllProductsCategoriesQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Find product category
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<ProductCategoryDto>> Find([FromQuery] FindProductCategoryQuery query)
        {
            return Ok(await Mediator.Send(query));
        }


        /// <summary>
        /// Add or update a product-category
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
   
        public async Task<ProductCategoryDto> AddOrUpdate(AddOrUpdateProductCategoryCommand command) {

            return await Mediator.Send(command);
        }


        [HttpDelete]
        public async Task<ActionResult> Delete([FromQuery] DeleteProductCategoryCommand command) {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
