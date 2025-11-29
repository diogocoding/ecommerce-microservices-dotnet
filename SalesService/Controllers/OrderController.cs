using Microsoft.AspNetCore.Mvc;
using SalesService.Data;
using SalesService.Models;
using RabbitMQ.Client; // Biblioteca do Rabbit
using System.Text;
using System.Text.Json;

namespace SalesService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly SalesContext _context;

        public OrderController(SalesContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder(Order order)
        {
            // 1. HTTP: Valida se existe no estoque
            // (Confira se a porta 5063 é a do seu StockService!)
            string stockUrl = "http://localhost:5063/api/product/" + order.ProductId;

            using (var httpClient = new HttpClient())
            {
                try 
                {
                    var response = await httpClient.GetAsync(stockUrl);
                    if (!response.IsSuccessStatusCode)
                        return BadRequest("Produto não encontrado no estoque. Venda cancelada.");
                }
                catch
                {
                    return StatusCode(500, "Erro ao conectar com o Estoque.");
                }
            }

            // 2. BANCO: Salva o pedido
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // 3. RABBITMQ: Notifica que a venda ocorreu (Agora com await!)
            await SendMessageToRabbitMQ(order);

            return Ok(order);
        }

        private async Task SendMessageToRabbitMQ(Order order)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            
            // Versão 7.0+ usa métodos Async
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            // Declara a fila
            await channel.QueueDeclareAsync(queue: "order-created",
                                            durable: false,
                                            exclusive: false,
                                            autoDelete: false,
                                            arguments: null);

            // Cria a mensagem
            string message = JsonSerializer.Serialize(order);
            var body = Encoding.UTF8.GetBytes(message);

            // Envia para a fila (Async)
            await channel.BasicPublishAsync(exchange: "",
                                            routingKey: "order-created",
                                            body: body);
        }
    }
}