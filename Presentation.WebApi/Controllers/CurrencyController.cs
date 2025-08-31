
using Application.MainModule.Currencies.Commands.AddOrUpdate;
using Application.MainModule.Currencies.Commands.Delete;
using Application.MainModule.Currencies.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{
    public class CurrencyController : BaseController
    {
        /// <summary>
        /// Create or update currency
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AddOrUpdate(AddOrUpdateCurrencyCommand command)
        {
            await Mediator.Send(command);
            return NoContent();
        }
        /// <summary>
        /// Get all currencies
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> All()
        {
            return Ok(await Mediator.Send(new AllCurrenciesQuery()));
        }
        /// <summary>
        /// Delete a currency
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteCurrencyCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}
