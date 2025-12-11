using Biblioteca;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Obter a connection string do appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Registrar o DbContext com MySQL (Pomelo)
builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

var app = builder.Build();

app.MapGet("/", () => "API Biblioteca Rodando!");

app.Run();
