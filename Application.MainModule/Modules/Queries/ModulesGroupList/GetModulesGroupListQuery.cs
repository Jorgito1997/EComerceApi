using MediatR;

namespace Application.MainModule.Modules.Queries.ModulesGroupList
{
    public class GetModulesGroupListQuery : IRequest<IEnumerable<ModuleGroupDto>>
    {

    }
}