using Hangfire.Dashboard;

namespace LoyaltyNet.Web.Infrastructure.Authentication.Hangfire;

internal sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return true;
    }
}
