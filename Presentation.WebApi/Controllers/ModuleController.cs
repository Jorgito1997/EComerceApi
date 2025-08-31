using Application.MainModule.Modules.Commands.AddOrUpdate;
using Application.MainModule.Modules.Commands.Delete;
using Application.MainModule.Modules.Queries.ModulesGroupList;
using Application.MainModule.Modules.Queries.ModulesList;
using Application.MainModule.Modules.Queries.UserModules;
using Domain.MainModule.Enums;
using Microsoft.AspNetCore.Mvc;
using Presentation.WebApi.Extensions;
using Presentation.WebApi.Filters;

namespace Presentation.WebApi.Controllers
{
    public class ModuleController : BaseController
    {

        [HttpGet]
        [PermissionRequirement(PermissionAction.List)]
        public async Task<IActionResult> All()
        {
            return Ok(await Mediator.Send(new GetModulesListQuery()));
        }

        [HttpGet]
        public async Task<IActionResult> Groups()
        {
            return Ok(await Mediator.Send(new GetModulesGroupListQuery()));
        }

        [HttpGet]
        public async Task<IActionResult> GetUserModules()
        {
            var q = new GetUserModulesQuery { UserId = User.GetUserId() };
            return Ok(await Mediator.Send(q));
        }

        [HttpPost]
        public async Task<IActionResult> AddOrUpdate([FromBody]AddOrUpdateModuleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteModuleCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}