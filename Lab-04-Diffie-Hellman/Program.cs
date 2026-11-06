using БПтД_ЛБ_4.Services;

var builder = WebApplication.CreateBuilder(args);

// Реєстрація контролерів API
builder.Services.AddControllers();

// Підключення SignalR
builder.Services.AddSignalR();

// Реєстрація сервісів чату та криптографії
builder.Services.AddSingleton<ChatService>();
builder.Services.AddSingleton<DiffieHellmanService>();
builder.Services.AddSingleton<EncryptionService>();

// Налаштування Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Swagger для тестування API
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Перенаправлення на HTTPS
app.UseHttpsRedirection();

// Підключення статичних файлів
app.UseDefaultFiles();
app.UseStaticFiles();

// Маршрути API
app.MapControllers();

// Маршрут чату SignalR
app.MapHub<БПтД_ЛБ_4.Hubs.ChatHub>("/chatHub");

app.Run();
