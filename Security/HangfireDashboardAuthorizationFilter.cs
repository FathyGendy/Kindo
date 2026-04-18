using Hangfire.Dashboard;

namespace Kindo.Security
{
    public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
    {
        private readonly bool _requireAdmin;

        public HangfireDashboardAuthorizationFilter(bool requireAdmin)
        {
            _requireAdmin = requireAdmin;
        }

        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();
            var user = httpContext?.User;

            if (user?.Identity?.IsAuthenticated != true)
                return false;

            if (!_requireAdmin)
                return true;

            return user.IsInRole("Admin");
        }
    }
}
