using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// The demo keeps its data in a small SQLite file beside the app.
var databasePath = Path.Combine(builder.Environment.ContentRootPath, "rostersync.db");
builder.Services.AddDbContext<RosterSync.Web.Data.RosterDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Roster") ?? $"Data Source={databasePath}"));
builder.Services.AddScoped<RosterSync.Web.Data.RosterStore>();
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


app.Run();
