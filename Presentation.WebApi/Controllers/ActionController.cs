using Application.MainModule.Actions.Queries.ActionsList;
using Application.MainModule.Common.Models;
using Application.MainModule.Configuration.Queries;
using Application.MainModule.Modules.Queries.ModulesList;
using Domain.MainModule.Enums;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApi.Filters;

namespace Presentation.WebApi.Controllers
{
    public class ActionController : BaseController
    {
        /// <summary>
        /// Get all actions
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> All()
        {
            return Ok(await Mediator.Send(new GetActionsListQuery()));
        }


    }
}
