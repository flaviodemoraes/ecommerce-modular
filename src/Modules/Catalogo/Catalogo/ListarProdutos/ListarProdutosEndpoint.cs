using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Catalogo.ListarProdutos;

internal static class ListarProdutosEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/produtos", (ListarProdutosHandler handler, CancellationToken ct) => handler.ExecutarAsync(ct));
}
