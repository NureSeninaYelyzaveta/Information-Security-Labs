using БПтД_ЛБ_5.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Реєстрація MVC
builder.Services.AddControllersWithViews();

// Підключення бази даних SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// Реєстрація HTTP-клієнта для платіжного сервісу LiqPay
builder.Services.AddHttpClient();

var app = builder.Build();

// Налаштування обробки HTTP-запитів
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Перенаправлення на HTTPS
app.UseHttpsRedirection();

// Підключення статичних файлів CSS, JavaScript та зображень
app.UseStaticFiles();

app.UseRouting();

// Авторизація
app.UseAuthorization();

// Налаштування маршруту за замовчуванням
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();
