using Domain.MainModule.Entities.Identity;

namespace Domain.MainModule.Entities.Business
{
    public class UserPermission
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int PermissionId { get; set; }
        public Permission Permission { get; set; }
    }
}