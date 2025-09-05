using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlePedidos.Data;
using ControlePedidos.Models;

namespace ControlePedidos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos([FromQuery] DateTime? data)
        {
            var pedidosQuery = _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .AsQueryable();

            if (data.HasValue)
            {
                pedidosQuery = pedidosQuery.Where(p => p.Data.Date == data.Value.Date);
            }

            var pedidos = await pedidosQuery.ToListAsync();
            return Ok(pedidos);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound();
            }

            return pedido;
        }

        [HttpPost]
        public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
        {
            if (pedido.Itens == null || pedido.Itens.Count == 0)
            {
                return BadRequest("O pedido deve conter ao menos um item.");
            }

            if (pedido.Itens.Any(i => i.Quantidade <= 0))
            {
                return BadRequest("Todos os itens devem ter quantidade maior que zero.");
            }

            pedido.Data = DateTime.Now;

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPedido), new { id = pedido.Id }, pedido);
        }


        [HttpGet("{id}/total")]
        public async Task<ActionResult<decimal>> GetValorTotal(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido == null)
            {
                return NotFound("Pedido não encontrado.");
            }

            decimal total = pedido.Itens.Sum(i => i.Quantidade * i.Produto.Preco);

            return Ok(total);
        }
    }
}
