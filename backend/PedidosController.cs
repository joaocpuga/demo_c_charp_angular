using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class PedidosController : ControllerBase
{
    private readonly PedidosDbContext _context;

    public PedidosController(PedidosDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pedido>>> GetPedidos()
    {
        return await _context.Pedidos.ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<Pedido>> PostPedido(Pedido pedido)
    {
        if (pedido.Quantidade >= 5 && pedido.Valor >= 100)
        {
            pedido.Valor *= 0.9m;
            pedido.Status = "Aprovado com Desconto";
        }
        else if (pedido.Valor >= 500)
        {
            pedido.Status = "Pendente - Risco Alto";
        }
        else
        {
            pedido.Status = "Aprovado";
        }

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPedidos), new { id = pedido.Id }, pedido);
    }
}
