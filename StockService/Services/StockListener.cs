using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using StockService.Data;
using StockService.Models;

namespace StockService.Services
{
    // BackgroundService é uma classe do .NET para rodar tarefas em segundo plano
    public class StockListener : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public StockListener(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory { HostName = "localhost" };
            
            // Conexão Async (RabbitMQ 7+)
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            // Garante que a fila existe
            await channel.QueueDeclareAsync(queue: "order-created",
                                            durable: false,
                                            exclusive: false,
                                            autoDelete: false,
                                            arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);

            // O que fazer quando chegar uma mensagem?
            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);

                // Aqui a mágica acontece!
                await UpdateStockAsync(message);
            };

            // Começa a escutar a fila
            await channel.BasicConsumeAsync(queue: "order-created",
                                            autoAck: true,
                                            consumer: consumer);

            // Mantém o serviço rodando até o app fechar
            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }

        private async Task UpdateStockAsync(string message)
        {
            try
            {
                // Como estamos em Background, precisamos criar um "escopo" para pegar o Banco
                using (var scope = _serviceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<StockContext>();
                    
                    // 1. Lê os dados do pedido que veio na mensagem
                    // Usamos uma classe anônima ou um DTO simples, pois só precisamos do ProductId e Quantity
                    var orderData = JsonSerializer.Deserialize<JsonElement>(message);
                    int productId = orderData.GetProperty("ProductId").GetInt32();
                    int quantity = orderData.GetProperty("Quantity").GetInt32();

                    // 2. Busca o produto no banco
                    var product = await context.Products.FindAsync(productId);

                    if (product != null)
                    {
                        // 3. Atualiza o estoque
                        product.StockQuantity -= quantity;
                        await context.SaveChangesAsync();
                        Console.WriteLine($"[Estoque] Produto {product.Name} atualizado! Novo estoque: {product.StockQuantity}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar mensagem: {ex.Message}");
            }
        }
    }
}