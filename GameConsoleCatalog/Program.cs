using GameConsoleCatalog.Model;
using GameConsoleCatalog.Rdb;

var builder = WebApplication.CreateBuilder(args);

// регистрация сервисов в IoC-контейнере
builder.Services.AddControllers();
builder.Services.AddTransient<IGameConsoleRepository, GameConsoleStorage>();
builder.Services.AddTransient<GameConsoleScenarios>();
builder.Services.AddDbContext<ApplicationDbContext>();

var app = builder.Build();

// подключение маршрутов api-контроллеров
app.MapControllers();

app.Run();
