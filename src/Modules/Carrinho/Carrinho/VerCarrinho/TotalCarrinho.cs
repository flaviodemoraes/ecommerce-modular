namespace Carrinho.VerCarrinho;

internal static class TotalCarrinho
{
    public static decimal Subtotal(IEnumerable<ItemVisto> itens) => itens.Sum(i => i.PrecoUnitario * i.Quantidade);

    public static decimal Total(decimal subtotal, decimal frete) => subtotal + frete;
}
