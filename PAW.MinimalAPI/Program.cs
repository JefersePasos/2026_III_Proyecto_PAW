using Microsoft.EntityFrameworkCore;
using PAW.DataAccess.MSSQL;
using PAW.DataAccess.Repositories;
using PAW.MinimalAPI.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Configuracion local por maquina (no se sube a git: ver .gitignore)
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// ---------------------------------------------------------------------------
// Dependency Injection (IoC)
// Los endpoints NO usan el DbContext de Entity Framework: reciben el repositorio
// de Tasks (IPawTaskRepository) por inyeccion de dependencias.
// El DbContext solo se registra porque el repositorio lo necesita internamente.
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("ProductDb")
    ?? throw new InvalidOperationException("Falta la cadena de conexion 'ProductDb' en appsettings.");

builder.Services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IPawTaskRepository, PawTaskRepository>();

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();

app.MapTaskEndpoints();

app.Run();
