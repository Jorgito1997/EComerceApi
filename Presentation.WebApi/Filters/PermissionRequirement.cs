using System.Security.Claims;
using Domain.MainModule.Enums;
using Infrastructure.Security.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Presentation.WebApi.Extensions;

namespace Presentation.WebApi.Filters
{
    public class PermissionRequirement : IAuthorizationRequirement
    {
        public PermissionRequirement(PermissionAction permission)
        {
            Permission = permission;
        }

        public PermissionAction Permission { get; }
    }

    public class PermissionRequirementAttribute : TypeFilterAttribute
    {
        public PermissionRequirementAttribute(PermissionAction permission) : base(typeof(ClaimRequirementFilter))
        {
            Arguments = new object[] { new Claim(nameof(permission), permission.ToString()) };
        }
    }


    public class ClaimRequirementFilter : IAuthorizationFilter
    {
        private readonly Claim _claim;

        public ClaimRequirementFilter(Claim claim)
        {
            _claim = claim;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            if (!(context.HttpContext.User.Identity?.IsAuthenticated ?? false))
                context.Result = new ObjectResult(null) { StatusCode = StatusCodes.Status401Unauthorized };
            else
            {

                var permissions = context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "Permissions");

                var action = context.ActionDescriptor as ControllerActionDescriptor;
                var currentPermission = $"{action?.ControllerName}.{_claim.Value}";

                if (permissions != null)
                {
                    var allPermissions = permissions.Value.Split(";");
                    var hasClaim = allPermissions.Any(c => c == currentPermission);
                    if (!hasClaim)
                    {
                        //TODO: No explicit permissions, is needed consult database
                        if (context.HttpContext.User.HasClaim(x => x.Type == "HasMorePermissions"))
                        {
                            var db =
                                context.HttpContext.RequestServices.GetService(typeof(ApplicationDbContext)) as
                                    ApplicationDbContext;
                            if (db != null)
                            {
                                var permission = db.Permissions.FirstOrDefault(x => x.Code == currentPermission);
                                if (permission != null)
                                {
                                    var userId = context.HttpContext.User.GetUserId();
                                    var userRoles = db.UserRoles.Where(x => x.UserId == userId).ToList();
                                }
                            }
                        }
                        else
                        {
                            context.Result = new ObjectResult(null)
                            {
                                StatusCode = StatusCodes.Status403Forbidden
                            };
                        }
                    }
                }
            }
        }
    }
}