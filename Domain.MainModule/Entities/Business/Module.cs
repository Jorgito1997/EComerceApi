namespace Domain.MainModule.Entities.Business
{
    public class Module
    {
        public int Id { get; set; } 
        public int? ParentModuleId { get; set; } //ParentModuleId == null then Parent; ParentModuleId != null then Child
        public string Name { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;

        public virtual ICollection<Permission> Permissions { get; set; }
    }
}