using Domain.MainModule.Entities.Business;
using Microsoft.AspNetCore.Identity;

namespace Domain.MainModule.Entities.Identity
{
    public class ApplicationUser : IdentityUser<int>
    {
        public string FirtsName { get; set; }
        public string LastName { get; set; }
        public int? BranchId { get; set; }
        public virtual ICollection<UserPermission> UserPermissions { get; set; }
        public virtual Branch? Branch { get; set; }

    }
}
