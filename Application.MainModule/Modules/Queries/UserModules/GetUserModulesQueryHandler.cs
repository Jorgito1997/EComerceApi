using Application.MainModule.Common.Interfaces;
using Application.MainModule.Modules.Queries.ModulesGroupList;
using Application.MainModule.Modules.Queries.ModulesList;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Modules.Queries.UserModules
{
    public class GetUserModulesQueryHandler : IRequestHandler<GetUserModulesQuery, IEnumerable<ModuleGroupDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetUserModulesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ModuleGroupDto>> Handle(GetUserModulesQuery request, CancellationToken cancellationToken)
        {
            var userRoles = _context.LocalUserRoles.Where(x => x.UserId == request.UserId).ToList();

            var modules = _context.Permissions
                .Include(x => x.RolPermissions)
                .Include(x => x.UserPermissions)
                .Include(x => x.Module)
                .AsEnumerable()
                .Where(x =>
                    x.RolPermissions.Any(a => userRoles.Any(r => r.RoleId == a.RolId)) ||
                    x.UserPermissions.Any(a => a.UserId == request.UserId))
                .Select(x => x.Module)
                .DistinctBy(x => x.Id)
                .ToList();


            var parents = modules.Where(x => !x.ParentModuleId.HasValue).ToList();
            var child = modules.Where(x => x.ParentModuleId.HasValue).ToList();

            var res = parents.Select(x => new ModuleGroupDto
            {
                Id = x.Id,
                Icon = x.Icon,
                Name = x.Name,
                Route = x.Route,
                Code = x.Code,
                Order = 0,
                Modules = child.Where(a => a.ParentModuleId == x.Id).Select(a => new ModuleDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Route = a.Route,
                    Icon = a.Icon,
                    Code = a.Code,
                    ParentModuleId = a.ParentModuleId
                })
            });

            return res;

        }
    }
}