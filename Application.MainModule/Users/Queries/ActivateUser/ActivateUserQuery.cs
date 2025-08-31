using Application.MainModule.Common.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Domain.MainModule.Entities.Identity;

namespace Application.MainModule.Users.Queries.ActivateUser
{
    public record ActivateUserQuery: IRequest
    {
        public string Email { get; set; }
        public string Token { get; set; }
    }

    public class ActivateUserQueryHandler : IRequestHandler<ActivateUserQuery>
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ActivateUserQueryHandler(UserManager<ApplicationUser> userManager)
        {
            this._userManager = userManager;
        }
        public async Task<Unit> Handle(ActivateUserQuery request, CancellationToken cancellationToken)
        {

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                throw new NotFoundException();
            var token = Base64UrlEncoder.Decode(request.Token);

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return Unit.Value;
        }
    }
}
