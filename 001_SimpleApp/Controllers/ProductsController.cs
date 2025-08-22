var builder = WebApplication.CreateBuilder(args);

// додаємо підтримку контролерів + представлень (MVC)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// увімкнемо маршрутизацію
app.UseRouting();

// стандартний маршрут MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Message}/{action=Message}/{id?}");

app.Run();