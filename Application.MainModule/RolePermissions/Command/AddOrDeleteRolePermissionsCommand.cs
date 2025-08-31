using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Permissions.Command.Delete;
using Application.MainModule.RolePermissions.Dto;
using Domain.MainModule.Entities.Business;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.RolePermissions.Command
{
    public class AddOrDeleteRolePermissionsCommand : IRequest
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public List<RolePermissionDto> permissions { get; set; }
    }

    public class AddOrDeleteRolePermissionsCommandHandler : IRequestHandler<AddOrDeleteRolePermissionsCommand>
    {
        private readonly IApplicationDbContext _context;

        public AddOrDeleteRolePermissionsCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(AddOrDeleteRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            foreach (var item in request.permissions)
            {
                var permission = _context.RolPermissions.FirstOrDefault(x => x.PermissionId == item.PermissionId && x.RolId == request.RoleId);

                if (permission != null)
                {
                    if (item.State == "deleted")
                    {
                        _context.RolPermissions.Remove(permission);
                    }
                } else
                {
                    _context.RolPermissions.Add(new RolPermission()
                    {
                        PermissionId = item.PermissionId,
                        RolId = request.RoleId
                    });
                }

            }


            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
