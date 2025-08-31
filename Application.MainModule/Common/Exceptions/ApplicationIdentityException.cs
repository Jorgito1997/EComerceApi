using Microsoft.AspNetCore.Identity;

namespace Application.MainModule.Common.Exceptions
{
    public class ApplicationIdentityException: Exception
    {
        public IDictionary<string, string[]> Errors { get; }
        public ApplicationIdentityException()
            : base("One or more validation failures have occurred.")
        {
            Errors = new Dictionary<string, string[]>();
        }
        public ApplicationIdentityException(IEnumerable<IdentityError> failures)
           : this()
        {
            Errors = failures
                .GroupBy(e => e.Code, e => e.Description)
                .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
        }
    }
}
