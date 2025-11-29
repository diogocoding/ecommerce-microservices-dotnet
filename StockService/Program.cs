using Microsoft.EntityFrameworkCore;
using StockService.Data;
using StockService.Services; // Importante para achar o StockListener

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURAÇÃO DOS SERVIÇOS ---

// Adiciona suporte a Controllers (API)
builder.Services.AddControllers();

// Configuração do Swagger (Documentação)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração do Banco de Dados (SQL Server)
builder.Services.AddDbContext<StockContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// [NOVO] Configuração do Robô Consumidor (RabbitMQ)
// Isso faz o StockListener rodar em segundo plano assim que o app inicia
builder.Services.AddHostedService<StockListener>();

var app = builder.Build();

// --- 2. CONFIGURAÇÃO DO APP (PIPELINE) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

// Mapeia os controllers para que a API funcione
app.MapControllers();

// Roda a aplicação
app.Run();