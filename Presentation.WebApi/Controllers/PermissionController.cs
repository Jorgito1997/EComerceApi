using Application.MainModule.Permissions.Command.Delete;
using Application.MainModule.Permissions.Command.UpdateRangePermissions;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{
    public class PermissionController : BaseController
    {
        [HttpGet]
        public async Task<IActionResult> All()
        {
            return Ok(await Mediator.Send(new GetPermissionsListQuery()));
        }


        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeletePermissionCommand command)
        {
            return Ok(await Mediator.Send(command));
        }

        [HttpPost]
        public async Task<IActionResult> Update([FromQuery] UpdateRangePermissionsCommand command)
        {
            return Ok(await Mediator.Send(command));
        }
    }
}