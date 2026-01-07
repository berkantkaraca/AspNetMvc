
using Microsoft.EntityFrameworkCore;


using MVC_DataTransfer.DependencyResolvers;


var builder = WebApplication.CreateBuilder(args);

//Services
builder.Services.AddControllersWithViews();


builder.Services.AddDbContextService();
builder.Services.AddRepositoryService();


//Pipeline
var app = builder.Build();

app.UseRouting();

app.UseStaticFiles();

//app.MapDefaultControllerRoute(); //Home/Index/id

app.MapControllerRoute(
    name: "default", 
    pattern: "{controller=Home}/{action=Index}/{id?}"
    );

app.Run();