using Microsoft.EntityFrameworkCore;

namespace Catalogo.Dados;

internal sealed class CatalogoDbContext(DbContextOptions<CatalogoDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
}

internal sealed class Produto
{
    public int Id { get; set; }
    public required string Nome { get; set; }
    public decimal Preco { get; set; }
    public decimal PesoKg { get; set; }
}
