using Application.MainModule.Common.Models;
using System.Security.Permissions;

namespace Application.MainModule.Permissions.Queries.PermissionsList
{
    public class PermissionDto : BaseDto
    {
        public string Code { get; set; } = string.Empty;
        public int ModuleId { get; set; }
        public int ActionId { get; set; }
    }
}