using Application.MainModule.Actions.Queries.ActionsList;
using Application.MainModule.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Modules.Queries.ModulesList
{
    public class GetModulesListQueryHandler : IRequestHandler<GetModulesListQuery, IEnumerable<ModuleDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetModulesListQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ModuleDto>> Handle(GetModulesListQuery request, CancellationToken cancellationToken)
        {
            return _context.Modules
                .Include(x => x.Permissions).ThenInclude(x => x.Action)
                .Select(x => new ModuleDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    ParentModuleId = x.ParentModuleId,
                    Route = x.Route,
                    Icon = x.Icon,
                    Code = x.Code,
                    Order = 0,
                    Actions = x.Permissions.AsEnumerable().GroupBy(a => a.ActionId).Select(a =>
                        new ActionDto { Id = a.Key, Name = a.Any() ? a.FirstOrDefault().Action.Name : string.Empty })
                });
        }
    }
}