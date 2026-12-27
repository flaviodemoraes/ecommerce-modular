namespace Frete.Contracts;

public interface ICalculadoraFrete
{
    // Retorna null quando o CEP é inválido.
    Task<FreteCalculado?> CalcularAsync(decimal pesoTotalKg, string cep, CancellationToken ct);
}

public record FreteCalculado(string Regiao, decimal Valor);
