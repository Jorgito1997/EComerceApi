using Application.MainModule.Common.Models;
using Application.MainModule.Users.Commands.ChangePasswordUser;
using Application.MainModule.Users.Commands.DeleteUser;
using Application.MainModule.Users.Commands.EditUser;
using Application.MainModule.Users.Commands.ForgotPassword;
using Application.MainModule.Users.Commands.LoginUser;
using Application.MainModule.Users.Commands.RegisterUser;
using Application.MainModule.Users.Commands.ResetPassword;
using Application.MainModule.Users.Queries.ActivateUser;
using Application.MainModule.Users.Queries.ListUsers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.WebApi.Controllers
{
    public class UserController : BaseController
    {
        /// <summary>
        /// Register user
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<int>> Register(RegisterUserCommand command)
        {
            return await Mediator.Send(command);

        }

        /// <summary>
        /// Login user
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<LoginResponseDTO>> Login(LoginUserCommand command)
        {
            return await Mediator.Send(command);
        }


        /// <summary>
        /// Activate user
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult> Activate([FromQuery] ActivateUserQuery query) {
            await Mediator.Send(query);
            return NoContent();
        }

        /// <summary>
        /// List paginated users
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<PaginatedList<ApplicationUserDto>>> ListPaginated([FromQuery] ListPaginatedUserQuery query) {
            return await Mediator.Send(query);
        }

        [HttpGet]
        public async Task<ActionResult<List<ApplicationUserDto>>> Find([FromQuery] FindUserQuery query)
        {
            return await Mediator.Send(query);
        }
        /// <summary>
        /// Delete user
        /// </summary>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id) {
            await Mediator.Send(new DeleteUserCommand(id));
            return NoContent();
        }

        /// <summary>
        /// Change password user 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost("{id:int}")]
        public async Task<ActionResult> ChangePassword(int id, [FromBody] ChangePasswordUserCommand command) {
            if (id != command.Id)
                return BadRequest();
            await Mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Forgot my password
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordCommand command) {
            await Mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// Reset password
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

        /// <summary>
        /// List of users
        /// </summary>
        /// <param name="query"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<ActionResult<List<ApplicationUserDto>>> List([FromQuery] ListUserQuery query)
        {
            return await Mediator.Send(query);
        }

        /// <summary>
        /// Edit user
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult> Edit(EditUserCommand command)
        {
            await Mediator.Send(command);
            return NoContent();
        }

    }
}
