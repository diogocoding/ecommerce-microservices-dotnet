using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockService.Data;
using StockService.Models;

namespace StockService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly StockContext _context;

        public ProductController(StockContext context)
        {
            _context = context;
        }

        // GET: api/product - Lista todos os produtos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        // POST: api/product - Cria um novo produto
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            // Validação simples: preço não pode ser zero ou negativo
            if (product.Price <= 0)
                return BadRequest("O preço deve ser maior que zero.");

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Retorna o código 201 Created e os dados do produto criado
            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }
        
        // GET: api/product/5 - Busca um produto pelo ID (Usaremos depois)
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            return product;
        }
    }
}