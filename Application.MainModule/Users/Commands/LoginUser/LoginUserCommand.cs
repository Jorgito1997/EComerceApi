using Application.MainModule.Common.Exceptions;
using Application.MainModule.Resources;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Domain.MainModule.Entities.Identity;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Entities.Business;

namespace Application.MainModule.Users.Commands.LoginUser
{
    public record LoginUserCommand: IRequest<LoginResponseDTO>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResponseDTO>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _inManager;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly IApplicationDbContext _context;

        public LoginUserCommandHandler(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> inManager,
            RoleManager<ApplicationRole> roleManager,
            IConfiguration configuration,
            IStringLocalizer<SharedResources> localizer, IApplicationDbContext context)
        {
            this._userManager = userManager;
            this._inManager = inManager;
            this._roleManager = roleManager;
            this._configuration = configuration;
            this._localizer = localizer;
            _context = context;
        }

        public async Task<LoginResponseDTO> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var loging = await _inManager.PasswordSignInAsync(
                request.Email,
                request.Password,
                isPersistent: false,
                lockoutOnFailure: false);

            if (loging.Succeeded)
            {

                return await CreateToken(this._userManager, request, cancellationToken);

            }

            throw new BadRequestException(_localizer["WrongCredentials"]);


        }

        private async Task<LoginResponseDTO> CreateToken(UserManager<ApplicationUser> userManager, LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user.Branch == null)
            {
                Branch branch = _context.Branches.Where(x => x.Id == user.BranchId).FirstOrDefault();
                if (branch == null)
                {
                    branch = _context.Branches.FirstOrDefault();
                    user.BranchId = branch.Id;
                    var result = await userManager.UpdateAsync(user);
                }
            }

            var perms = _context.Permissions.Select(x => x.Code).ToList();

            var claims = new List<Claim>() {
                new Claim("Email", request.Email),
                new Claim("Name", user.FirtsName, ClaimTypes.Name),
                new Claim("Id", user.Id.ToString(), ClaimTypes.PrimarySid),
                new Claim("Branch", user.BranchId.HasValue ? user.BranchId.Value.ToString() : "0", ClaimTypes.PrimarySid),

                //new Claim("Permissions", string.Join(";", perms)),
            };

            //var claimsDB = await _userManager.GetClaimsAsync(user);
            //claims.AddRange(claimsDB);

            var nameRoles = await _userManager.GetRolesAsync(user);
            claims.Add(new Claim("Rols", string.Join(";", nameRoles)));

            List<string> stringsPerms = new List<string>();

            foreach (var r in nameRoles)
            {
                var rol = await _roleManager.FindByNameAsync(r);
                //var roleclaimsDB = await _roleManager.GetClaimsAsync(rol);
                var pss = _context.RolPermissions.Where(rp => rp.RolId == rol.Id).Select(x => x.PermissionId.ToString()).ToList();

                stringsPerms.AddRange(pss);

                //claims.AddRange(roleclaimsDB);
            }

            claims.Add(new Claim("Permissions", string.Join(";", stringsPerms)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["keyJWT"]));
            var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expired = DateTime.UtcNow.AddDays(30);
            var segutityTokend = new JwtSecurityToken(
                issuer: null,
                audience: null,
                claims: claims,
                expires: expired,
                signingCredentials: cred
                );
         
            return new LoginResponseDTO()
            {
                Token = new JwtSecurityTokenHandler().WriteToken(segutityTokend),
                Email = user.Email,
                TokenExpirationDate = expired,
                FirstName = user.FirtsName,
                LastName = user.LastName

            };
        }

    }
}
