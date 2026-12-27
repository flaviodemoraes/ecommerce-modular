using Frete.CalcularFrete;
using Frete.Dados;

namespace Ecommerce.Tests;

public class RegraFreteTests
{
    private static readonly TarifaRegiao Tarifa = new(0, "Sudeste", ValorBase: 10m, ValorPorKgAdicional: 2m);

    [Theory]
    [InlineData("0.3", "10")] // abaixo de 1 kg
    [InlineData("1", "10")]   // exatamente 1 kg
    [InlineData("1.1", "12")] // fração conta como kg inteiro
    [InlineData("3", "14")]
    public void Calcula_base_mais_adicional_por_kg(string peso, string esperado) =>
        Assert.Equal(decimal.Parse(esperado, System.Globalization.CultureInfo.InvariantCulture),
            RegraFrete.Calcular(Tarifa, decimal.Parse(peso, System.Globalization.CultureInfo.InvariantCulture)));

    [Theory]
    [InlineData("01001000", 0)]
    [InlineData("90010-000", 9)]
    [InlineData("123", null)]
    [InlineData("abcdefgh", null)]
    public void Identifica_a_regiao_pelo_primeiro_digito(string cep, int? esperado) =>
        Assert.Equal(esperado, RegraFrete.PrimeiroDigito(cep));
}
