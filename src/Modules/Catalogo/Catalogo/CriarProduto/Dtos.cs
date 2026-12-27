namespace Catalogo.CriarProduto;

internal sealed record CriarProdutoRequest(string Nome, decimal Preco, decimal PesoKg);

internal sealed record ProdutoCriado(int Id, string Nome, decimal Preco, decimal PesoKg);
