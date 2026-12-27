using Microsoft.EntityFrameworkCore;

namespace Frete.Dados;

internal sealed class FreteDbContext(DbContextOptions<FreteDbContext> options) : DbContext(options)
{
    public DbSet<TarifaRegiao> Tarifas => Set<TarifaRegiao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var tarifa = modelBuilder.Entity<TarifaRegiao>();
        tarifa.HasKey(t => t.PrimeiroDigito);
        tarifa.Property(t => t.PrimeiroDigito).ValueGeneratedNever();

        // Valores fictícios. O primeiro dígito do CEP define a região.
        tarifa.HasData(Enumerable.Range(0, 10).Select(digito => digito switch
        {
            <= 3 => new TarifaRegiao(digito, "Sudeste", 10m, 2m),
            <= 6 => new TarifaRegiao(digito, "Nordeste", 20m, 4m),
            7 => new TarifaRegiao(digito, "Centro-Oeste/Norte", 25m, 5m),
            _ => new TarifaRegiao(digito, "Sul", 15m, 3m)
        }));
    }
}

internal sealed record TarifaRegiao(int PrimeiroDigito, string Regiao, decimal ValorBase, decimal ValorPorKgAdicional);
