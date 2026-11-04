
using БПтД_ЛБ_3.Services;

var builder = WebApplication.CreateBuilder(args);

// Реєстрація контролерів
builder.Services.AddControllers();

// Реєстрація сервісів
builder.Services.AddScoped<FileHashService>();
builder.Services.AddScoped<HashCollisionGenerator>();

// Налаштування Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Налаштування середовища розробки
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Налаштування HTTPS та статичних файлів
app.UseHttpsRedirection();

app.UseDefaultFiles();
app.UseStaticFiles();

// Підключення контролерів
app.MapControllers();

// Запуск застосунку
app.Run();
