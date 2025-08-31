namespace Domain.MainModule.Entities.Business
{
    public class Permission
    {
        public int Id { get; set; }
        public string Code { get; set; }

        public int ModuleId { get; set; }
        public Module Module { get; set; }

        public int ActionId { get; set; }
        public Action Action { get; set; }


        public virtual ICollection<UserPermission> UserPermissions { get; set; }
        public virtual ICollection<RolPermission> RolPermissions { get; set; }
    }
}
