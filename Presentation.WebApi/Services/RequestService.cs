using Application.MainModule.Common.Interfaces;
using Presentation.WebApi.Extensions;

namespace Presentation.WebApi.Services
{
    public class RequestService : IRequestService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IHostEnvironment _environment;

        public RequestService(IHttpContextAccessor httpContextAccessor, IHostEnvironment environment)
        {
            _httpContextAccessor = httpContextAccessor;
            _environment = environment;
        }

        public string GetServerBaseUrl()
        {
            return $"{(_httpContextAccessor.HttpContext.Request.IsHttps || _environment.IsProduction() ? "https" : "http")}://{_httpContextAccessor.HttpContext.Request.Host}";
        }

        public int GetUserId()
        {
            return _httpContextAccessor?.HttpContext?.User.GetUserId() ?? 0;
        }

        public int GetUserRolId()
        {
            return _httpContextAccessor?.HttpContext?.User.GetUserRolId() ?? 0;
        }
    }
}
