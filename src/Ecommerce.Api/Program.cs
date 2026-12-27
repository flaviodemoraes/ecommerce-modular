using Carrinho;
using Catalogo;
using Frete;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddCatalogoModule()
    .AddFreteModule()
    .AddCarrinhoModule();
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapCatalogoEndpoints();
app.MapFreteEndpoints();
app.MapCarrinhoEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                                                          // /openapi/v1.json
    app.MapScalarApiReference(o => o.DisableAgent().DisableTelemetry());       // /scalar
    app.MapGet("/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
}

app.Run();
