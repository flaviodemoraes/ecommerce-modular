# Ecommerce: monólito modular com vertical slices (.NET 10)

Projeto de estudo. Prefira código simples e curto.

## Mapa dos módulos

| Módulo   | Funcionalidades               | Banco       | Usa                                |
|----------|-------------------------------|-------------|------------------------------------|
| Catalogo | CriarProduto, ListarProdutos  | catalogo.db | nenhum                             |
| Frete    | CalcularFrete                 | frete.db    | nenhum                             |
| Carrinho | AdicionarItem, VerCarrinho    | carrinho.db | Catalogo.Contracts, Frete.Contracts |

- `src/Ecommerce.Api`: só registra e mapeia os módulos.
- `src/Modules/<Modulo>/<Modulo>.Contracts`: interfaces e DTOs que outros módulos usam.
- `src/Modules/<Modulo>/<Modulo>`: implementação. Uma pasta por funcionalidade; `Dados/` tem o DbContext.
- `tests/Ecommerce.Tests`: regra de frete, total do carrinho e arquitetura.

## Regras

- Um módulo só referencia o `Contracts` de outro, nunca a implementação.
- Classes de implementação são `internal`. Público só `Add<Modulo>Module` e `Map<Modulo>Endpoints`.
- Cada módulo tem seu DbContext e seu arquivo SQLite. Nenhum acessa os dados de outro.
- Minimal APIs e EF Core. Sem MediatR, AutoMapper, repository genérico ou microsserviços.

## Comandos (na raiz)

```
dotnet build
dotnet test
dotnet run --project src/Ecommerce.Api
```

A API sobe em http://localhost:5229. Tela de testes (Scalar) em /scalar (a raiz `/` redireciona para lá), só em Development.
Exemplos de chamadas em `ecommerce.http`.

Os bancos são criados em `src/Ecommerce.Api/` com `EnsureCreated`, sem migrations.
Se mudar uma entidade, apague o `.db` do módulo.

## Como criar uma funcionalidade

1. Crie a pasta `src/Modules/<Modulo>/<Modulo>/<Funcionalidade>/`.
2. Crie `Dtos.cs`, `<Funcionalidade>Handler.cs` e `<Funcionalidade>Endpoint.cs`, todos `internal`.
3. Em `<Modulo>Module.cs`, registre o handler em `Add...` e chame `Endpoint.Map` em `Map...`.
4. Precisa de outro módulo? Use a interface do `Contracts` dele; se faltar algo, acrescente lá.
5. Acrescente a chamada em `ecommerce.http` e teste as regras de negócio.
