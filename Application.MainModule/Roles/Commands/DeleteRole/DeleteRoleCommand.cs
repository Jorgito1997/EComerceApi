using Application.MainModule.Common.Exceptions;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.MainModule.Roles.Commands.DeleteRole
{
    public record DeleteRoleCommand(int Id): IRequest
    {
    }

    public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand>
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public DeleteRoleCommandHandler(RoleManager<ApplicationRole> roleManager)
        {
            this._roleManager = roleManager;
        }

        public async Task<Unit> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            var role = await _roleManager.FindByIdAsync(request.Id.ToString());
            if (role == null)
                throw new NotFoundException(nameof(ApplicationRole), request.Id);
            var result = await _roleManager.DeleteAsync(role);
            if (!result.Succeeded)
                throw new ApplicationIdentityException(result.Errors);
            return Unit.Value;
        }
    }
}
