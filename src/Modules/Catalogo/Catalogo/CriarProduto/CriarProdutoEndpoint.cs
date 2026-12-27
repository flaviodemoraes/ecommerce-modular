using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Catalogo.CriarProduto;

internal static class CriarProdutoEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/produtos", async (CriarProdutoRequest request, CriarProdutoHandler handler, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(request.Nome) || request.Preco <= 0 || request.PesoKg <= 0)
                return Results.BadRequest("Informe nome, preço e peso maiores que zero.");

            var produto = await handler.ExecutarAsync(request, ct);
            return Results.Created($"/produtos/{produto.Id}", produto);
        });
}
