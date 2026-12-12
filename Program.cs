using Microsoft.EntityFrameworkCore;
using QuickRecipesApp.Database;
using QuickRecipesApp.Services.Abstractions;
using QuickRecipesApp.Services.Implementations;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<QuickRecipesAppDatabaseContext>(e => e.UseNpgsql(builder.Configuration.GetConnectionString("WebAppDatabase")));
builder.Services.AddScoped<IReteteServices,ReteteServices>();
builder.Services.AddScoped<IUtilizatorServices,UtilizatorServices>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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
