
using Application.MainModule.OrderSatuses.Queries.AllServices;
using Domain.MainModule.Enums;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApi.Filters;


namespace Presentation.WebApi.Controllers
{
    public class PaymentModeController : BaseController
    {
        /// <summary>
        /// Get all payment modes
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> All()
        {
            return Ok(await Mediator.Send(new AllPaymentModesQuery()));
        }
    }
}
