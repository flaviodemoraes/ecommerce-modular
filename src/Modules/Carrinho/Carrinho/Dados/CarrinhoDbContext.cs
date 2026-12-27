using Microsoft.EntityFrameworkCore;

namespace Carrinho.Dados;

internal sealed class CarrinhoDbContext(DbContextOptions<CarrinhoDbContext> options) : DbContext(options)
{
    public DbSet<ItemCarrinho> Itens => Set<ItemCarrinho>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<ItemCarrinho>().HasKey(i => new { i.CarrinhoId, i.ProdutoId });
}

// Guarda só o id do produto: nome, preço e peso pertencem ao Catalogo.
internal sealed class ItemCarrinho
{
    public int CarrinhoId { get; set; }
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
}
