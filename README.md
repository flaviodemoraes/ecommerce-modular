# ecommerce-modular

Projeto de estudo: um mini e-commerce em **monólito modular** com **vertical slices**, em .NET 10, Minimal APIs, EF Core e SQLite. A prioridade é deixar a arquitetura fácil de entender, com pouco código.

## Por que um monólito modular

Em um monólito comum, qualquer parte do código pode usar qualquer outra, e com o tempo tudo fica acoplado. Microsserviços resolvem isso separando em vários processos, mas trazem rede, deploy independente, falhas parciais e consistência distribuída.

O monólito modular fica no meio:

- **Uma aplicação só:** um build, um processo, uma chamada de método entre módulos.
- **Fronteiras de verdade:** cada módulo esconde a implementação e publica apenas um contrato.
- **Dados separados:** cada módulo tem seu próprio banco e ninguém lê a tabela do outro.
- **Caminho de saída:** se um módulo precisar virar um serviço, a dependência dos outros já passa por uma interface.

O custo: mais projetos, e informações de outro módulo são buscadas pelo contrato, sem `JOIN`.

## Por que vertical slices

Cada funcionalidade é uma **pasta** com o endpoint, o handler e os DTOs. Para entender ou mudar o "Ver carrinho", você abre uma pasta só, em vez de percorrer camadas de controllers, services e repositories.

Por isso não há MediatR, AutoMapper nem repository genérico: o endpoint chama o handler, e o handler usa o `DbContext`.

## Desenho

```mermaid
flowchart TD
    Api["Ecommerce.Api<br/>registra os módulos"]

    subgraph Carrinho
        Car["Carrinho<br/>AdicionarItem, VerCarrinho"]
        CarDb[("carrinho.db")]
    end

    subgraph Catalogo
        CatC["Catalogo.Contracts<br/>ICatalogoProdutos"]
        Cat["Catalogo<br/>CriarProduto, ListarProdutos"]
        CatDb[("catalogo.db")]
    end

    subgraph Frete
        FreC["Frete.Contracts<br/>ICalculadoraFrete"]
        Fre["Frete<br/>CalcularFrete"]
        FreDb[("frete.db")]
    end

    Api --> Car
    Api --> Cat
    Api --> Fre
    Car -->|usa| CatC
    Car -->|usa| FreC
    Cat -->|implementa| CatC
    Fre -->|implementa| FreC
    Car --> CarDb
    Cat --> CatDb
    Fre --> FreDb
```

`Carrinho.Contracts` existe, mas está vazio: nenhum módulo consome o Carrinho.

### Estrutura de pastas

```text
src/
  Ecommerce.Api/                 sobe a aplicação
  Modules/<Modulo>/
    <Modulo>.Contracts/          interfaces e DTOs públicos
    <Modulo>/
      <Funcionalidade>/          endpoint, handler e DTOs
      Dados/                     entidades e DbContext
      <Modulo>Module.cs          Add<Modulo>Module e Map<Modulo>Endpoints
tests/Ecommerce.Tests/           frete, total do carrinho e arquitetura
```

### Regras

- Um módulo só referencia o `Contracts` de outro, nunca a implementação.
- As classes de implementação são `internal`. Só o registro do módulo é público.
- Cada módulo tem seu `DbContext` e seu arquivo SQLite.

Um teste de arquitetura falha se um módulo referenciar a implementação de outro.

### Exemplo: o caminho de `VerCarrinho`

```mermaid
sequenceDiagram
    participant C as Cliente
    participant V as VerCarrinho (Carrinho)
    participant P as ICatalogoProdutos (Catalogo)
    participant F as ICalculadoraFrete (Frete)

    C->>V: GET /carrinhos/1?cep=01001-000
    V->>V: lê os itens em carrinho.db
    V->>P: ObterPorIdsAsync(ids)
    P-->>V: nome, preço e peso
    V->>F: CalcularAsync(peso total, cep)
    F-->>V: região e valor
    V-->>C: itens, subtotal, frete e total
```

## Como rodar

**Pré-requisito:** [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) ou mais novo, com o runtime do ASP.NET Core 10. Para usar o Visual Studio, a versão 2026.

```bash
git clone https://github.com/flaviodemoraes/ecommerce-modular.git
cd ecommerce-modular
dotnet run --project src/Ecommerce.Api
```

Abra <http://localhost:5229>. Você cai na tela do [Scalar](http://localhost:5229/scalar), onde dá para testar todas as rotas.

No Visual Studio, abra `Ecommerce.slnx`, defina `Ecommerce.Api` como projeto de inicialização, pressione F5 e acesse o mesmo endereço.

Os bancos são criados na primeira execução, em `src/Ecommerce.Api/`. Não há migrations: se mudar uma entidade, apague o `.db` do módulo.

### Chamadas

| Método | Rota | O que faz |
|---|---|---|
| POST | `/produtos` | Cria um produto |
| GET | `/produtos` | Lista os produtos |
| POST | `/carrinhos/{id}/itens` | Adiciona um item |
| GET | `/carrinhos/{id}?cep=01001-000` | Mostra itens, subtotal, frete e total |
| POST | `/frete/calcular` | Calcula o frete por peso e CEP |

Crie um produto antes de adicioná-lo ao carrinho. Há exemplos prontos em [ecommerce.http](ecommerce.http).

### Regra de frete (fictícia)

O primeiro dígito do CEP define a região. O valor base cobre o primeiro kg, e cada kg ou fração a mais soma um adicional.

| Primeiro dígito | Região | Base | Por kg adicional |
|---|---|---|---|
| 0 a 3 | Sudeste | R$ 10 | R$ 2 |
| 4 a 6 | Nordeste | R$ 20 | R$ 4 |
| 7 | Centro-Oeste/Norte | R$ 25 | R$ 5 |
| 8 e 9 | Sul | R$ 15 | R$ 3 |

## Testes

```bash
dotnet test
```
