using BpmSystem.Api.Data;
using BpmSystem.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Получаем строку подключения из appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Регистрируем AppDbContext с использованием PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<TicketService>();

builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

app.UseCors();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//тестовое заполнение БД
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BpmSystem.Api.Data.AppDbContext>();

    // Проверяем, есть ли уже данные в таблице. Если пусто — наполняем
    if (!context.Users.Any())
    {
        var engineer = new BpmSystem.Api.Models.User { FullName = "Дмитрий Сидоров", Role = "Engineer" };
        context.Users.Add(engineer);
        context.SaveChanges();

        context.Tickets.AddRange(
            new BpmSystem.Api.Models.Ticket
            {
                Title = "Тестовое задание №1",
                Description = "Описание первой автоматической заявки из кода C#.",
                Status = "New"
            },
            new BpmSystem.Api.Models.Ticket
            {
                Title = "Тестовое задание №2",
                Description = "Описание второй заявки, назначенной на инженера.",
                Status = "InProgress",
                EngineerId = engineer.Id
            }
        );
        context.SaveChanges();
    }
}

app.Run();
