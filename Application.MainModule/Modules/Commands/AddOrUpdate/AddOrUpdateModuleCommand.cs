using Application.MainModule.Modules.Queries.ModulesList;
using MediatR;

namespace Application.MainModule.Modules.Commands.AddOrUpdate
{
    public class AddOrUpdateModuleCommand : IRequest<ModuleDto>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentModuleId { get; set; }
        public int Order { get; set; }
        public string Route { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public IEnumerable<int> Actions { get; set; } = new List<int>();
    }
}