using Biblioteca.Application;
using Biblioteca.Domain;
using Biblioteca.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<LivroService>();
builder.Services.AddSingleton<ILivroRepository, LivroRepository>();

var app = builder.Build();

app.MapOpenApi();

app.MapControllers();

app.Run();
