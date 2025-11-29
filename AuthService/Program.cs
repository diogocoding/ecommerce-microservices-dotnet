var builder = WebApplication.CreateBuilder(args);

// 1. Adiciona suporte aos Controllers (para ler o seu AuthController)
builder.Services.AddControllers();

// 2. Configura o Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Ativa o Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

// 4. Mapeia os endpoints dos Controllers
app.MapControllers();

app.Run();