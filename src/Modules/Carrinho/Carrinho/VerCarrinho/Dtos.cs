namespace Carrinho.VerCarrinho;

internal sealed record ItemVisto(int ProdutoId, string Nome, decimal PrecoUnitario, int Quantidade);

internal sealed record CarrinhoVisto(
    int CarrinhoId, IReadOnlyList<ItemVisto> Itens, decimal Subtotal, decimal Frete, decimal Total);
