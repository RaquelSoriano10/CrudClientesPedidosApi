using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CrudClientesPedidosApi.Data;
using CrudClientesPedidosApi.Models;
using CrudClientesPedidosApi.DTOs;

namespace CrudClientesPedidosApi.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PedidosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> Get()
        {
            return Ok(await _context.Pedidos.ToListAsync());
        }

        [HttpPost]
        public async Task<ActionResult> Post(PedidoDTO dto)
        {
            var pedido = new Pedido
            {
                Descripcion = dto.Descripcion,
                Monto = dto.Monto,
                ClienteId = dto.ClienteId
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return Ok(pedido);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, PedidoDTO dto)
        {
            var pedido = await _context.Pedidos.FindAsync(id);

            if (pedido == null)
                return NotFound();

            pedido.Descripcion = dto.Descripcion;
            pedido.Monto = dto.Monto;
            pedido.ClienteId = dto.ClienteId;

            await _context.SaveChangesAsync();

            return Ok(pedido);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);

            if (pedido == null)
                return NotFound();

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}