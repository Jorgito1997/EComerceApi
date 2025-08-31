using Domain.MainModule.Entities.Business;
using Microsoft.AspNetCore.Identity;

namespace Domain.MainModule.Entities.Identity
{
    public class ApplicationRole : IdentityRole<int>
    {
        public string? Description { get; set; }
        public virtual ICollection<RolPermission> RolPermissions { get; set; }
    }
}
