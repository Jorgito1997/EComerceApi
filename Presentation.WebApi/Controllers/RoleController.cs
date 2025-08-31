using Application.MainModule.Common.Models;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Application.MainModule.Roles.Commands.CreateRol;
using Application.MainModule.Roles.Commands.DeleteRole;
using Application.MainModule.Roles.Queries.AllRols;
using Application.MainModule.Roles.Queries.RolPermissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{

    public class RoleController: BaseController
    {

        /// <summary>
        /// All roles
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<RoleDto>>> All() {
            return await Mediator.Send(new AllRoleQuery() { });
        }

        /// <summary>
        /// Return all role permissions
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<PermissionDto>>> AllPermissions([FromQuery] RolPermissionsQuery query)
        {
            return await Mediator.Send(query);
        }


        /// <summary>
        /// Create role
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
   
        public async Task<ActionResult<RoleDto>> Create(CreateRolCommand command) {

            return await Mediator.Send(command);
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id) {
            await Mediator.Send(new DeleteRoleCommand(id));
            return NoContent();
        }
    }
}
