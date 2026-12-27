using Frete.Dados;

namespace Frete.CalcularFrete;

internal static class RegraFrete
{
    // Aceita "01001000" ou "01001-000".
    public static int? PrimeiroDigito(string cep)
    {
        var digitos = cep.Replace("-", "");
        return digitos.Length == 8 && digitos.All(char.IsAsciiDigit) ? digitos[0] - '0' : null;
    }

    // Valor base cobre o primeiro kg; cada kg (ou fração) acima disso é cobrado à parte.
    public static decimal Calcular(TarifaRegiao tarifa, decimal pesoKg) =>
        tarifa.ValorBase + Math.Ceiling(Math.Max(0m, pesoKg - 1m)) * tarifa.ValorPorKgAdicional;
}
