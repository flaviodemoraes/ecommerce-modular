using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Carrinho.AdicionarItem;

internal static class AdicionarItemEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/carrinhos/{carrinhoId:int}/itens",
            async (int carrinhoId, AdicionarItemRequest request, AdicionarItemHandler handler, CancellationToken ct) =>
            {
                if (request.Quantidade <= 0)
                    return Results.BadRequest("A quantidade deve ser maior que zero.");

                return await handler.ExecutarAsync(carrinhoId, request, ct)
                    ? Results.NoContent()
                    : Results.NotFound("Produto não encontrado.");
            });
}
