using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Permissions.Command.Delete;
using Domain.MainModule.Entities.Business;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.RolePermissions.Command
{
    public class AddOrDeleteRolePermissionCommand : IRequest
    {
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
        public bool? Delete { get; set; }
    }

    public class AddOrDeleteRolePermissionCommandHandler : IRequestHandler<AddOrDeleteRolePermissionCommand>
    {
        private readonly IApplicationDbContext _context;

        public AddOrDeleteRolePermissionCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(AddOrDeleteRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = _context.RolPermissions.FirstOrDefault(x => x.PermissionId == request.PermissionId && x.RolId == request.RoleId);

            if ((bool)request.Delete)
            {
                if (permission != null)
                    _context.RolPermissions.Remove(permission);
            } else
            {
                if (permission == null)
                {
                    _context.RolPermissions.Add(new RolPermission()
                    {
                        PermissionId = request.PermissionId,
                        RolId = request.RoleId
                    });
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
