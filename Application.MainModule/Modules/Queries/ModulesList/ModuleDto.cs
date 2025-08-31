using Application.MainModule.Actions.Queries.ActionsList;
using Application.MainModule.Common.Models;

namespace Application.MainModule.Modules.Queries.ModulesList
{
    public class ModuleDto : BaseDto
    {
        public ModuleDto()
        {
            Actions = new List<ActionDto>();
        }

        public int? ParentModuleId { get; set; }
        public int Order { get; set; }
        public string Route { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public IEnumerable<ActionDto> Actions { get; set; }
    }
}