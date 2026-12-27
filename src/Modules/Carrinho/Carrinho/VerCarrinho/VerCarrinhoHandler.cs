using Carrinho.Dados;
using Catalogo.Contracts;
using Frete.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Carrinho.VerCarrinho;

internal sealed class VerCarrinhoHandler(CarrinhoDbContext db, ICatalogoProdutos catalogo, ICalculadoraFrete calculadora)
{
    // Retorna null quando o CEP é inválido.
    public async Task<CarrinhoVisto?> ExecutarAsync(int carrinhoId, string cep, CancellationToken ct)
    {
        var itens = await db.Itens.Where(i => i.CarrinhoId == carrinhoId).ToListAsync(ct);

        var produtos = (await catalogo.ObterPorIdsAsync(itens.Select(i => i.ProdutoId).ToList(), ct))
            .ToDictionary(p => p.Id);

        var vistos = itens
            .Select(i => new ItemVisto(i.ProdutoId, produtos[i.ProdutoId].Nome, produtos[i.ProdutoId].Preco, i.Quantidade))
            .ToList();
        var pesoTotalKg = itens.Sum(i => produtos[i.ProdutoId].PesoKg * i.Quantidade);

        var frete = await calculadora.CalcularAsync(pesoTotalKg, cep, ct);
        if (frete is null)
            return null;

        var valorFrete = vistos.Count == 0 ? 0m : frete.Valor; // carrinho vazio não paga frete
        var subtotal = TotalCarrinho.Subtotal(vistos);

        return new CarrinhoVisto(carrinhoId, vistos, subtotal, valorFrete, TotalCarrinho.Total(subtotal, valorFrete));
    }
}
