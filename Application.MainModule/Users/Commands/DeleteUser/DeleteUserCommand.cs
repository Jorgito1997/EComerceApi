using Application.MainModule.Common.Exceptions;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.MainModule.Users.Commands.DeleteUser
{
    public record DeleteUserCommand(int id): IRequest
    {
    }

    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DeleteUserCommandHandler(UserManager<ApplicationUser> userManager)
        {
            this._userManager = userManager;
        }

        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.id.ToString());
            if (user == null)
                throw new NotFoundException("User not exist");

            // var result = await _userManager.DeleteAsync(user);

            // Deshabilitar el usuario
            user.LockoutEnabled = true;

            // O alternativamente para desactivar sin bloquear:
            // user.IsEnabled = false; // Si tienes esta propiedad en tu modelo

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
                return Unit.Value;
            throw new ApplicationIdentityException(result.Errors);

        }
    }
}
