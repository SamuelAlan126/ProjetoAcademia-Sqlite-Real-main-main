using AcademiaAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("academia");

builder.Services.AddDbContext<AcademiaContext>(static options =>
    options.UseSqlite("Data Source=academia.db"));

// Adiciona política CORS
builder.Services.AddCors(static options =>
{
    options.AddPolicy("PermitirTudo", static policy =>
    {
        policy.AllowAnyOrigin()    // Permite qualquer origem (ideal para testes)
              .AllowAnyMethod()    // Permite qualquer método HTTP (GET, POST, PUT, DELETE)
              .AllowAnyHeader();   // Permite qualquer cabeçalho
    });

    // Exemplo mais seguro (origens específicas)
    // options.AddPolicy("PermitirFrontEnd", policy =>
    // {
    //     policy.WithOrigins("http://localhost:3000", "https://meusite.com")
    //           .AllowAnyMethod()
    //           .AllowAnyHeader();
    // });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ativa CORS antes dos endpoints
app.UseCors("PermitirTudo"); // ou "PermitirFrontEnd" se usar política restrita

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();
app.Run();
