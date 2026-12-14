using Microsoft.EntityFrameworkCore;
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// The demo keeps its data in a small SQLite file beside the app.
var databasePath = Path.Combine(builder.Environment.ContentRootPath, "rostersync.db");
builder.Services.AddDbContext<RosterSync.Web.Data.RosterDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Roster") ?? $"Data Source={databasePath}"));
builder.Services.AddScoped<RosterSync.Web.Data.RosterStore>();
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
    await scope.ServiceProvider.GetRequiredService<RosterSync.Web.Data.RosterStore>().PrepareAsync();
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
// The Hangfire dashboard, at /hangfire. By default it only answers requests from this computer.
app.UseHangfireDashboard("/hangfire");

// Run the sync every five minutes, unless the settings say otherwise.
app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<RosterSync.Web.Jobs.SyncJob>(
    "roster-sync",
    job => job.RunAsync(),
    app.Configuration["Sync:Cron"] ?? "*/5 * * * *");

app.Run();
