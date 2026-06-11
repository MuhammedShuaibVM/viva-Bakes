using viva_Bakes.Data;
using viva_Bakes.Filters;
using viva_Bakes.Routing;
using viva_Bakes.Services;

var builder = WebApplication.CreateBuilder(args);

var appDataPath = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(appDataPath);

BranchRegistry.Configure(builder.Configuration, appDataPath);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IBranchContextAccessor, BranchContextAccessor>();
builder.Services.AddScoped<BakeryDataService>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<BranchRouteFilter>();
});

builder.Services.AddRouting(options =>
{
    options.ConstraintMap.Add("branch", typeof(BranchRouteConstraint));
});

var app = builder.Build();

DatabaseInitializer.InitializeAllBranches();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Branch/Error");
}

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "branch",
    pattern: "{branch:branch}/{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Branch}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
