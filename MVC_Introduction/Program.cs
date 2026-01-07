//Model View Controller
//Controller: istekleri ilk karþýlayan mekanizma
//View: Sayfalarýn ait olduðu alan. (html)
//Model: model classlarýn barýndýrýldýðý alan.


using MVC_Introduction.Repositories.Abstracts;
using MVC_Introduction.Repositories.Concretes;

var builder=WebApplication.CreateBuilder(args);

//services
builder.Services.AddMvc();

//Instance Services
//Singleton: sadece bir adet instance alýr. Her istek ile birlikte bu instance verilir.
//Transient: her istek ile birlikte yeni bir instance alýnýr.
//Scoped: Tek istek boyunca bir instance alýr.
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();


var app=builder.Build();

//    /contact => Ýletiþim Sayfasý
//    /about=> hakkýmýzda sayfasý


//Minimal Request
//app.MapGet("/contact", () =>"Ýletiþim");
//app.MapGet("/about", ()=>"Hakkýmýzda");

//Routing (Rota)
app.UseRouting();

app.UseEndpoints(endpoints =>
{
    //proje ayaða kaldýrýldýðýnda varsayýlan olarak Home adýnda bir controller ve bu controller içerisinde Index adýnda bir metot'a istek yönlendirilecek.

    endpoints.MapDefaultControllerRoute();
    //Home/Index/id

});

//pipeline
app.Run();