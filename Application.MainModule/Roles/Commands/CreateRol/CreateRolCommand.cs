using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Roles.Queries.AllRols;
using AutoMapper;
using Domain.MainModule.Entities.Business;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Roles.Commands.CreateRol
{
    public record CreateRolCommand:IRequest<RoleDto>
    {
        public string Name { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<int> PermissionsIds { get; set; }
    }

    public class CreateRolCommandHandler : IRequestHandler<CreateRolCommand, RoleDto>
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public CreateRolCommandHandler(
            RoleManager<ApplicationRole> roleManager,
            IApplicationDbContext context,
            IMapper mapper)
        {
            this._roleManager = roleManager;
            this._context = context;
            this._mapper = mapper;
        }

        public async Task<RoleDto> Handle(CreateRolCommand request, CancellationToken cancellationToken)
        {
            

            var newRole = new ApplicationRole()
            {
                Name = request.Name,
                Description = request.Description,
            };

            var result = await _roleManager.CreateAsync(newRole);

            if (!result.Succeeded)
            {
                throw new ApplicationIdentityException(result.Errors);
            }

            foreach (var id in request.PermissionsIds)
            {
                if (await _context.Permissions.AnyAsync(x => x.Id == id))
                    _context.RolPermissions.Add(new RolPermission() { PermissionId = id, RolId = newRole.Id });
            }
            await _context.SaveChangesAsync(cancellationToken);

            return _mapper.Map<RoleDto>(newRole);
        }
    }
}

