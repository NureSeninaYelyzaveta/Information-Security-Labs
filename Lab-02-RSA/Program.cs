var builder = WebApplication.CreateBuilder(args);

// Додавання підтримки контролерів
builder.Services.AddControllers();

// Налаштування Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Налаштування Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Увімкнення статичних файлів
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

// Підключення контролерів
app.MapControllers();

// Запуск сервера
app.Run();
