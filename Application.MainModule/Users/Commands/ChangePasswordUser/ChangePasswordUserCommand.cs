using Application.MainModule.Common.Exceptions;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.MainModule.Users.Commands.ChangePasswordUser
{
    public record ChangePasswordUserCommand: IRequest
    {
        public int Id { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }

    public class ChangePasswordUserCommandHandler : IRequestHandler<ChangePasswordUserCommand>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ChangePasswordUserCommandHandler(UserManager<ApplicationUser> userManager)
        {
            this._userManager = userManager;
        }

        public async Task<Unit> Handle(ChangePasswordUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id.ToString());
            if (user == null)
                throw new NotFoundException("User",request.Id);

            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if(result.Succeeded)
                return Unit.Value;
            throw new ApplicationIdentityException(result.Errors);
        }
    }
}
