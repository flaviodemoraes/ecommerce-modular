using Carrinho.AdicionarItem;
using Carrinho.Dados;
using Carrinho.VerCarrinho;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Carrinho;

public static class CarrinhoModule
{
    public static IServiceCollection AddCarrinhoModule(this IServiceCollection services)
    {
        services.AddDbContext<CarrinhoDbContext>(o => o.UseSqlite("Data Source=carrinho.db"));
        services.AddHostedService<CriarBancoCarrinho>();
        services.AddScoped<AdicionarItemHandler>();
        services.AddScoped<VerCarrinhoHandler>();
        return services;
    }

    public static IEndpointRouteBuilder MapCarrinhoEndpoints(this IEndpointRouteBuilder app)
    {
        AdicionarItemEndpoint.Map(app);
        VerCarrinhoEndpoint.Map(app);
        return app;
    }
}
