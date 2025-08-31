using Domain.MainModule.Entities.Identity;

namespace Domain.MainModule.Entities.Business
{
    public class RolPermission
    {
        public int Id { get; set; }

        public int RolId { get; set;}
        public ApplicationRole Role { get; set; }

        public int PermissionId { get; set; }
        public Permission Permission { get; set; }
    }
}
