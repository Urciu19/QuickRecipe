using Microsoft.EntityFrameworkCore;
using QuickRecipesApp.Database;
using QuickRecipesApp.Services.Abstractions;
using QuickRecipesApp.Services.Implementations;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<QuickRecipesAppDatabaseContext>(e => e.UseNpgsql(builder.Configuration.GetConnectionString("WebAppDatabase")));
builder.Services.AddScoped<IReteteServices,ReteteServices>();
builder.Services.AddScoped<IUtilizatorServices,UtilizatorServices>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<QuickRecipesAppDatabaseContext>();
    db.Database.Migrate();
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Utilizator}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
