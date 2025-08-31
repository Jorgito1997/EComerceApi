using Domain.MainModule.Enums;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApi.Filters;
using Application.MainModule.Customers.Commands.AddOrUpdate;
using Application.MainModule.Customers.Commands.Delete;
using Application.MainModule.Customers.Queries.AllCheck;
using Application.MainModule.Customers.Dtos;
using Application.MainModule.Common.Models;

using Application.MainModule.Customers.Queries;

namespace Presentation.WebApi.Controllers
{
    public class CustomerController : BaseController
    {
        /// <summary>
        /// Create or update a Customer
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<CustomerDto>> AddOrUpdate(AddOrUpdateCustomerCommand command)
        {
            return await Mediator.Send(command);
        }
        /// <summary>
        /// Get all Customers
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<PaginatedStaticList<CustomerDto>>> All([FromQuery] AllCustomersQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Find a Customer
        /// </summary>
        /// <returns></returns>

        [HttpGet]
        public async Task<ActionResult<CustomerDto>> Find([FromQuery] FindCustomerQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Search a Customer
        /// </summary>
        /// <returns></returns>

        [HttpGet]
        public async Task<ActionResult<CustomerDto>> Search([FromQuery] SearchCustomerQuery query)
        {
            return Ok(await Mediator.Send(query));
        }

        /// <summary>
        /// Delete a Customer
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteCustomerCommand command)
        {
            await Mediator.Send(command);
            return Ok();
        }
    }
}
