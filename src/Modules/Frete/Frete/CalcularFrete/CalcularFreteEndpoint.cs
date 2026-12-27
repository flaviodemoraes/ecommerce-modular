using Frete.Contracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Frete.CalcularFrete;

internal static class CalcularFreteEndpoint
{
    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/frete/calcular", async (CalcularFreteRequest request, ICalculadoraFrete calculadora, CancellationToken ct) =>
        {
            if (request.PesoTotalKg <= 0 || request.Cep is null)
                return Results.BadRequest("Informe o CEP e um peso maior que zero.");

            var frete = await calculadora.CalcularAsync(request.PesoTotalKg, request.Cep, ct);
            return frete is null ? Results.BadRequest("CEP inválido.") : Results.Ok(frete);
        });
}
