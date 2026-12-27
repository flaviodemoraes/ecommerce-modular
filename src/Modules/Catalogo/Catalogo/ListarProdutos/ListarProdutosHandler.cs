using Catalogo.Dados;
using Microsoft.EntityFrameworkCore;

namespace Catalogo.ListarProdutos;

internal sealed class ListarProdutosHandler(CatalogoDbContext db)
{
    public Task<List<ProdutoListado>> ExecutarAsync(CancellationToken ct) =>
        db.Produtos
            .OrderBy(p => p.Id)
            .Select(p => new ProdutoListado(p.Id, p.Nome, p.Preco, p.PesoKg))
            .ToListAsync(ct);
}
