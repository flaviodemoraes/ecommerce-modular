using Frete.Contracts;
using Frete.Dados;

namespace Frete.CalcularFrete;

// Atende o endpoint e também os outros módulos, via ICalculadoraFrete.
internal sealed class CalcularFreteHandler(FreteDbContext db) : ICalculadoraFrete
{
    public async Task<FreteCalculado?> CalcularAsync(decimal pesoTotalKg, string cep, CancellationToken ct)
    {
        if (RegraFrete.PrimeiroDigito(cep) is not { } digito)
            return null;

        var tarifa = await db.Tarifas.FindAsync([digito], ct)
            ?? throw new InvalidOperationException($"Sem tarifa para o dígito {digito}.");

        return new FreteCalculado(tarifa.Regiao, RegraFrete.Calcular(tarifa, pesoTotalKg));
    }
}
