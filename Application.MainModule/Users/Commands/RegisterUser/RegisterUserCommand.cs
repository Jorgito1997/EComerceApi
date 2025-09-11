using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Resources;
using Domain.MainModule.Configuration;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using Domain.MainModule.Entities.Identity;

namespace Application.MainModule.Users.Commands.RegisterUser
{
    public record RegisterUserCommand : IRequest<int>
    {
        public string FrirtName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int? BranchId { get; set; }
        public IList<int> RolesIds { get; set; }
    }

    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, int>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IStringLocalizer<SharedResources> _localizer;
        //private readonly IEmailService _emailService;
        private readonly IApplicationDbContext _context;
        //private readonly IUrlHelper _urlHelper;

        public RegisterUserCommandHandler(UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IStringLocalizer<SharedResources> localizer,
            IEmailService emailService,
            IApplicationDbContext context
            //IUrlHelper urlHelper
            )
        {
            this._userManager = userManager;
            this._roleManager = roleManager;
            this._localizer = localizer;
            //this._emailService = emailService;
            this._context = context;
            //this._urlHelper = urlHelper;
        }

        public async Task<int> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var passHascher = new PasswordHasher<ApplicationUser>();

            var branchId = request.BranchId.HasValue ? request.BranchId : _context.Branches.FirstOrDefault().Id;

            var user = new ApplicationUser()
            {
                UserName = request.Email,
                FirtsName = request.FrirtName,
                LastName = request.LastName,
                NormalizedUserName = request.Email,
                Email = request.Email,
                NormalizedEmail = request.Email,
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                BranchId = branchId
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                throw new ApplicationIdentityException(result.Errors);

            var server = await _context.Configurations.FirstOrDefaultAsync(x =>
                   x.Type == ConfigurationType.Application &&
                   x.Key == "UrlFrontend");

            if (!request.RolesIds.Any())
            {
                request.RolesIds.Add(_context.LocalRoles.Where(x => x.Name == "Usuario").FirstOrDefault().Id);
            }

            foreach (var rolId in request.RolesIds)
            {
                var rol = await _roleManager.FindByIdAsync(rolId.ToString());
                if (rol != null)
                    await _userManager.AddToRoleAsync(user, rol.Name);
            }

            //if (server == null) throw new UnconfiguredServiceExecption(
            //    string.Format("The parameter {0} has not been configured.", "UrlFrontend"));

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var formatToken = Base64UrlEncoder.Encode(token);
            var urlController = /*_urlHelper.Action("Activate", new { token = formatToken, email = user.Email });*/ "";

            //var confirmationLink = $"{server.Value}{urlController}";

            //    await _emailService.SendAccountConfirmation(user.Email, user.UserName, confirmationLink);

            user.LockoutEnabled = false;
            await _userManager.UpdateAsync(user);

            return user.Id;

        }
    }
}
