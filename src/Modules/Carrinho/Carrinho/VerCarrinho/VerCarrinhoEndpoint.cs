using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Carrinho.VerCarrinho;

internal static class VerCarrinhoEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/carrinhos/{carrinhoId:int}",
            async (int carrinhoId, string cep, VerCarrinhoHandler handler, CancellationToken ct) =>
            {
                var carrinho = await handler.ExecutarAsync(carrinhoId, cep, ct);
                return carrinho is null ? Results.BadRequest("CEP inválido.") : Results.Ok(carrinho);
            });
}
