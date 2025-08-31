using Application.MainModule.Modules.Queries.ModulesList;

namespace Application.MainModule.Modules.Queries.ModulesGroupList
{
    public class ModuleGroupDto : ModuleDto
    {
        public ModuleGroupDto()
        {
            Modules = new List<ModuleDto>();
        }
        public bool IsRoot => !Modules.Any();
        public IEnumerable<ModuleDto> Modules { get; set; }
    }
}
