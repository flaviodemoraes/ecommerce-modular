namespace Catalogo.Contracts;

public interface ICatalogoProdutos
{
    // Ids que não existem ficam de fora do resultado.
    Task<IReadOnlyList<ProdutoResumo>> ObterPorIdsAsync(IReadOnlyCollection<int> ids, CancellationToken ct);
}

public record ProdutoResumo(int Id, string Nome, decimal Preco, decimal PesoKg);
