using Hangfire;
using Hangfire.Dashboard;

namespace RosterSync.Web.Jobs;

/// <summary>
/// Lets only signed-in people into Hangfire's dashboard, which can start the
/// sync. Hangfire's own default lets in anyone using this computer instead.
/// </summary>
public class SignedInOnly : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        return context.GetHttpContext().User.Identity?.IsAuthenticated == true;
    }
}
