using Application.MainModule.Modules.Queries.ModulesGroupList;
using MediatR;

namespace Application.MainModule.Modules.Queries.UserModules
{
    public class GetUserModulesQuery : IRequest<IEnumerable<ModuleGroupDto>>
    {
        public int UserId { get; set; }
    }
}
