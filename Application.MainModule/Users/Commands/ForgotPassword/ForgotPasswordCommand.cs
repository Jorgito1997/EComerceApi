using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Configuration;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Application.MainModule.Users.Commands.ForgotPassword
{
    public record ForgotPasswordCommand() : IRequest {
        public string Email { get; set; }
    }

    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IApplicationDbContext _context;
        //private readonly IUrlHelper _urlHelper;
        private readonly IEmailService _emailService;

        public ForgotPasswordCommandHandler(
            UserManager<ApplicationUser> userManager,
            IApplicationDbContext context,
            //IUrlHelper urlHelper,
            IEmailService emailService
            )
        {
            this._userManager = userManager;
            this._context = context;
            //this._urlHelper = urlHelper;
            this._emailService = emailService;
        }

        public async Task<Unit> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            var server = await _context.Configurations.FirstOrDefaultAsync(x =>
                  x.Type == ConfigurationType.Application &&
                  x.Key == "UrlFrontend");
            if (server == null) throw new UnconfiguredServiceExecption(
                   string.Format("The parameter {0} has not been configured.", "UrlFrontend"));

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                throw new NotFoundException("User", request.Email);

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var formatToken = Base64UrlEncoder.Encode(token);
            var urlController = /*_urlHelper.Action("ResetPassword", new { token = formatToken, email = user.Email });*/ "";
            var confirmationLink = $"{server.Value}{urlController}";
            await _emailService.SendResetPasswordToken(user.Email, confirmationLink);
            return Unit.Value;
        }

     
    }

}
