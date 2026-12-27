using Frete.CalcularFrete;
using Frete.Contracts;
using Frete.Dados;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Frete;

public static class FreteModule
{
    public static IServiceCollection AddFreteModule(this IServiceCollection services)
    {
        services.AddDbContext<FreteDbContext>(o => o.UseSqlite("Data Source=frete.db"));
        services.AddHostedService<CriarBancoFrete>();
        services.AddScoped<ICalculadoraFrete, CalcularFreteHandler>();
        return services;
    }

    public static IEndpointRouteBuilder MapFreteEndpoints(this IEndpointRouteBuilder app)
    {
        CalcularFreteEndpoint.Map(app);
        return app;
    }
}
