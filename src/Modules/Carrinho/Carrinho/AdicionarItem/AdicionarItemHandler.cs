using Carrinho.Dados;
using Catalogo.Contracts;

namespace Carrinho.AdicionarItem;

internal sealed class AdicionarItemHandler(CarrinhoDbContext db, ICatalogoProdutos catalogo)
{
    // Retorna false quando o produto não existe no catálogo.
    public async Task<bool> ExecutarAsync(int carrinhoId, AdicionarItemRequest request, CancellationToken ct)
    {
        var produtos = await catalogo.ObterPorIdsAsync([request.ProdutoId], ct);
        if (produtos.Count == 0)
            return false;

        var item = await db.Itens.FindAsync([carrinhoId, request.ProdutoId], ct);
        if (item is null)
        {
            item = new ItemCarrinho { CarrinhoId = carrinhoId, ProdutoId = request.ProdutoId };
            db.Itens.Add(item);
        }

        item.Quantidade += request.Quantidade;
        await db.SaveChangesAsync(ct);
        return true;
    }
}
