using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Users.Commands.ChangePasswordUser;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Users.Commands.EditUser
{
    public record EditUserCommand : IRequest
    {
        public string Email { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
    }

    public class EditUserCommandHandler : IRequestHandler<EditUserCommand>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IApplicationDbContext _context;
        public EditUserCommandHandler(UserManager<ApplicationUser> userManager, IApplicationDbContext context)
        {
            this._userManager = userManager;
            _context = context;
        }

        public async Task<Unit> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user != null)
            {
                user.FirtsName = request.Name;
                user.LastName = request.LastName;

                await _userManager.UpdateAsync(user);
            }

            return Unit.Value;
        }
    }
}
