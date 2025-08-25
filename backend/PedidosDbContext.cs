using Microsoft.EntityFrameworkCore;

public class PedidosDbContext : DbContext
{
    public DbSet<Pedido> Pedidos { get; set; }

    public PedidosDbContext(DbContextOptions<PedidosDbContext> options) : base(options) { }
}
