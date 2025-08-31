using Application.MainModule.Common.Exceptions;
using AutoMapper.Internal;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Application.MainModule.Users.Commands.ResetPassword
{
    public record ResetPasswordCommand : IRequest
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string? Token { get; set; }
        public string Password { get; set; }
    }

    public class ResetPasswordHandler : IRequestHandler<ResetPasswordCommand>
    {
        public const string SuperAdmin = "Administrador principal";
        public const string Administrador = "Administrator";
        public const string Tecnico = "Técnico";
        public const string Secretaria = "Secretaria";

        private readonly UserManager<ApplicationUser> _userManager;

        public ResetPasswordHandler(UserManager<ApplicationUser> userManager)
        {
            this._userManager = userManager;
        }
        public async Task<Unit> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var curUser = await _userManager.FindByIdAsync(request.UserId);

            if (curUser == null)
                throw new NotFoundException();

            var curUserRoles = await _userManager.GetRolesAsync(curUser);

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
                throw new NotFoundException();

            var userRoles = await _userManager.GetRolesAsync(user);

            if (curUserRoles.Count > 0 && userRoles.Count > 0) {

                if ((curUserRoles[0] == Administrador) && (userRoles[0] == SuperAdmin))
                {


                    throw new InvalidOperationException("No tiene privilegios para cambiar la contraseña del " + SuperAdmin);
                } else
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                    //var token = Base64UrlEncoder.Decode(request.Token);

                    var result = await _userManager.ResetPasswordAsync(user, token, request.Password);

                    if (!result.Succeeded)
                        throw new ApplicationIdentityException(result.Errors);

                    return Unit.Value;
                }
            }

            throw new InvalidOperationException("Error de verificación de rol");
        }
    }
}
