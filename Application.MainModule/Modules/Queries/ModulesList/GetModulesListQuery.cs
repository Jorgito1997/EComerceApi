using MediatR;

namespace Application.MainModule.Modules.Queries.ModulesList
{
    public class GetModulesListQuery : IRequest<IEnumerable<ModuleDto>>
    {
    }
}