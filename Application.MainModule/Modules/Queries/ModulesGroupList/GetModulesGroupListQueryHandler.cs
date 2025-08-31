using Application.MainModule.Actions.Queries.ActionsList;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Modules.Queries.ModulesList;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Modules.Queries.ModulesGroupList
{
    public class GetModulesGroupListQueryHandler : IRequestHandler<GetModulesGroupListQuery, IEnumerable<ModuleGroupDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetModulesGroupListQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ModuleGroupDto>> Handle(GetModulesGroupListQuery request, CancellationToken cancellationToken)
        {
            var modules = _context.Modules
                .Include(x => x.Permissions)
                .ThenInclude(x => x.Action)
                .AsQueryable();


            var parent = modules.Where(x => x.ParentModuleId == null).ToList();
            var child = modules.Where(x => x.ParentModuleId.HasValue).ToList();

            return parent.Select(x => new ModuleGroupDto
            {
                Id = x.Id,
                Icon = x.Icon,
                Name = x.Name,
                Route = x.Route,
                Actions = _context.Permissions.Where(p => p.ModuleId == x.Id).Select(p => new ActionDto()
                {
                    Id = p.Action.Id,
                    Name = p.Action.Name
                }),
                Modules = child.Where(a => a.ParentModuleId == x.Id).Select(y => new ModuleDto
                {
                    Id = y.Id,
                    Name = y.Name, 
                    Route = y.Route,
                    Icon = y.Icon,
                    Actions = y.Permissions.Select(z => new ActionDto()
                    {
                        Id = z.ActionId,
                        Name = z.Action.Name,
                    })
                })
            });
        }
    }
}