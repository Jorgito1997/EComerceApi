using Application.MainModule.RolePermissions.Command;
using Application.MainModule.Roles.Commands.CreateRol;
using Application.MainModule.Roles.Queries.AllRols;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{
    public class RolePermissionController : BaseController
    {

        /// <summary>
        /// Add or delete role permission
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AddOrDelete(AddOrDeleteRolePermissionCommand command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Add or delete role permissions
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> AddOrDeletePermissions(AddOrDeleteRolePermissionsCommand command)
        {
            await Mediator.Send(command);
            return NoContent();
        }
    }
}
