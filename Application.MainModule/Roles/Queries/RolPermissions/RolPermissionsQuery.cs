using Application.MainModule.Common.Interfaces;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Application.MainModule.Roles.Queries.AllRols;
using AutoMapper;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Roles.Queries.RolPermissions
{ 
    public record RolPermissionsQuery : IRequest<List<PermissionDto>>
    {
        public int Id { get; set; }
    }

    public class RolPermissionsQueryHandler : IRequestHandler<RolPermissionsQuery, List<PermissionDto>>
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IMapper _mapper;
        IApplicationDbContext _context;

        public RolPermissionsQueryHandler(IApplicationDbContext context,
            RoleManager<ApplicationRole> roleManager,
            IMapper mapper)
        {
            this._roleManager = roleManager;
            this._mapper = mapper;
            _context = context;
        }

        public async Task<List<PermissionDto>> Handle(RolPermissionsQuery request, CancellationToken cancellationToken)
        {
            var perms = _context.RolPermissions.Where(p => p.Role.Id == request.Id).Select(p => new PermissionDto()
            {
                Id = p.Permission.Id,
                ActionId = p.Permission.ActionId,
                Code = p.Permission.Code,
                Name = p.Permission.Action.Name,
                ModuleId = p.Permission.ModuleId
            }).ToList();

            return perms;
        }
    }
}
