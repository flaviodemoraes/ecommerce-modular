using Catalogo.Contracts;
using Catalogo.CriarProduto;
using Catalogo.Dados;
using Catalogo.ListarProdutos;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogo;

public static class CatalogoModule
{
    public static IServiceCollection AddCatalogoModule(this IServiceCollection services)
    {
        services.AddDbContext<CatalogoDbContext>(o => o.UseSqlite("Data Source=catalogo.db"));
        services.AddHostedService<CriarBancoCatalogo>();
        services.AddScoped<CriarProdutoHandler>();
        services.AddScoped<ListarProdutosHandler>();
        services.AddScoped<ICatalogoProdutos, CatalogoProdutos>();
        return services;
    }

    public static IEndpointRouteBuilder MapCatalogoEndpoints(this IEndpointRouteBuilder app)
    {
        CriarProdutoEndpoint.Map(app);
        ListarProdutosEndpoint.Map(app);
        return app;
    }
}
