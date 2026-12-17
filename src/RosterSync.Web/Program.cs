using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RosterSync.Web.Controllers;
using RosterSync.Web.Data;
using RosterSync.Web.Jobs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// The demo keeps its data in a small SQLite file beside the app.
var databasePath = Path.Combine(builder.Environment.ContentRootPath, "rostersync.db");
builder.Services.AddDbContext<RosterDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Roster") ?? $"Data Source={databasePath}"));
builder.Services.AddScoped<RosterStore>();

// Sign-in, through ASP.NET Core Identity. It keeps the sign-ins in the same
// database, stores passwords as slow hashes, and counts wrong tries.
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>(options =>
    {
        // Length is the only password rule. Rules about digits, capitals and
        // symbols make passwords harder to remember, not harder to guess.
        options.Password.RequiredLength = AccountController.PasswordMin;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredUniqueChars = 1;

        // Five wrong passwords in a row lock that sign-in for 15 minutes.
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<RosterDbContext>();

// The sign-in cookie. Identity already makes it unreadable to scripts and
// unsendable from other sites; this names it and points it at our pages.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "RosterSync.SignIn";
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.SlidingExpiration = true;
});

// Hangfire runs the sync on a schedule. Its own bookkeeping is kept in memory.
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseInMemoryStorage());
builder.Services.AddHangfireServer();

var app = builder.Build();
// Create the database on first start and fill it with the demo data.
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<RosterStore>().PrepareAsync();
}
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// Who is signed in, then whether they may see the page. In that order.
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Every page needs someone signed in, except the few marked [AllowAnonymous]:
// signing in, registering and the error page. The stylesheet is not affected,
// because it is served by MapStaticAssets above, not by a controller.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets()
    .RequireAuthorization();

// The Hangfire dashboard, at /hangfire. It can start the sync, so it needs
// someone signed in too. It comes after UseAuthentication, so it can tell.
app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = new IDashboardAuthorizationFilter[] { new SignedInOnly() },
});

// Run the sync every five minutes, unless the settings say otherwise.
app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<SyncJob>(
    "roster-sync",
    job => job.RunAsync(),
    app.Configuration["Sync:Cron"] ?? "*/5 * * * *");

app.Run();

// Lets the tests start the app. Top-level statements produce a Program class
// that another project can only use if it is declared public.
public partial class Program
{
}
