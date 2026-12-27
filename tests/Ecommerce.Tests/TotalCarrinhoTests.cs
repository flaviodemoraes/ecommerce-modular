using Carrinho.VerCarrinho;

namespace Ecommerce.Tests;

public class TotalCarrinhoTests
{
    [Fact]
    public void Total_e_subtotal_dos_itens_mais_frete()
    {
        ItemVisto[] itens = [new(1, "Livro", 50m, 2), new(2, "Caneta", 3.5m, 4)];

        var subtotal = TotalCarrinho.Subtotal(itens);

        Assert.Equal(114m, subtotal);
        Assert.Equal(126m, TotalCarrinho.Total(subtotal, frete: 12m));
    }

    [Fact]
    public void Carrinho_vazio_tem_subtotal_zero() => Assert.Equal(0m, TotalCarrinho.Subtotal([]));
}
