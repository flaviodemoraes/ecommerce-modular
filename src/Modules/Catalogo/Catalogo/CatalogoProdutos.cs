using Catalogo.Contracts;
using Catalogo.Dados;
using Microsoft.EntityFrameworkCore;

namespace Catalogo;

// O que o Catalogo oferece aos outros módulos.
internal sealed class CatalogoProdutos(CatalogoDbContext db) : ICatalogoProdutos
{
    public async Task<IReadOnlyList<ProdutoResumo>> ObterPorIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct) =>
        await db.Produtos
            .Where(p => ids.Contains(p.Id))
            .Select(p => new ProdutoResumo(p.Id, p.Nome, p.Preco, p.PesoKg))
            .ToListAsync(ct);
}
