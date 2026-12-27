using Catalogo.Dados;

namespace Catalogo.CriarProduto;

internal sealed class CriarProdutoHandler(CatalogoDbContext db)
{
    public async Task<ProdutoCriado> ExecutarAsync(CriarProdutoRequest request, CancellationToken ct)
    {
        var produto = new Produto { Nome = request.Nome, Preco = request.Preco, PesoKg = request.PesoKg };
        db.Produtos.Add(produto);
        await db.SaveChangesAsync(ct);
        return new ProdutoCriado(produto.Id, produto.Nome, produto.Preco, produto.PesoKg);
    }
}
