using System.Security.Claims;

namespace Presentation.WebApi.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUserId(this ClaimsPrincipal? principal)
        {
            if (principal == null) return 0;
            var id = principal.Claims.FirstOrDefault(x => x.Type == "Id")?.Value;
            return int.TryParse(id, out var result) ? result : 0;
        }

        public static int GetUserRolId(this ClaimsPrincipal? principal)
        {
            if (principal == null) return 0;
            var id = principal.Claims.FirstOrDefault(x => x.Type == "RolId")?.Value;
            return int.TryParse(id, out var result) ? result : 0;
        }
    }
}