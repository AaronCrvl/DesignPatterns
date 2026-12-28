# Strategy Pattern - Calculando fretes

## Referências

- [Strategy Pattern - Refactoring Guru](https://refactoring.guru/design-patterns/strategy)
- [Injeção de dependência no .NET (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection)

## Diagrama de Classes do Strategy

![Diagrama de classes do Strategy Pattern](image.png)

O diagrama representa a `CalculadoraDeFrete` como contexto. Ela guarda uma `IFreteStrategy` e delega o cálculo, sem saber qual das três regras recebeu.

## Fluxo de execução

![Fluxo do Strategy: a estratégia é encaixada no contexto, o cliente chama CalcularFrete, o contexto delega e o valor volta](assets/fluxo.gif)

O cliente faz sempre a mesma chamada. O que muda o valor é a estratégia encaixada no contexto. O GIF mostra as três estratégias do projeto com o mesmo pedido, de 4 kg e 300 km.

## Objetivo

O Strategy Pattern é um padrão comportamental que separa cada variação de um algoritmo em sua própria classe, todas com o mesmo contrato. Assim, dá para trocar a regra sem alterar quem a utiliza.

Sem o padrão, a calculadora teria um `if/else` para cada tipo de frete e precisaria ser editada a cada regra nova. Com ele, uma regra nova é uma classe nova.

Neste projeto, utilizo o Strategy para calcular o frete de uma transportadora, a BrTransportes, que trabalha com entrega expressa, entrega normal e retirada no local.

## Como funciona

O endpoint `POST /v1/calcular/frete` recebe o peso e a distância. Ele cria a `CalculadoraDeFrete` com a estratégia registrada na injeção de dependência e devolve o valor calculado.

A calculadora só repassa a chamada:

```csharp
public decimal CalcularFrete(decimal peso, int distancia)
{
    return _estrategia.Calcular(peso, distancia);
}
```

Cada estratégia tem a sua regra:

| Estratégia | Regra | 4 kg e 300 km |
|---|---|---|
| `FreteExpresso` | 3 × (peso × 0,5) + distância × 0,2 | 66,00 |
| `FreteNormal` | peso × 0,5 + distância × 0,2 | 62,00 |
| `RetirarNoLocal` | sem custo | 0,00 |

A solução está dividida em projetos:

- **[BrTransportes.Domain](src/BrTransportes.Domain):** entidade `OrcamentoFrete`.
- **[BrTransportes.Application](src/BrTransportes.Application):** DTO de entrada do endpoint.
- **[BrTransportes.Infrastructure](src/BrTransportes.Infrastructure):** contexto, contratos e estratégias do padrão.
- **[BrTransportes.Api](src/BrTransportes.Api):** Minimal API que registra a estratégia e expõe o endpoint.

## Objetos do padrão no projeto

- **Cliente:** endpoint Minimal API em [Program.cs](src/BrTransportes.Api/Program.cs), que cria o contexto e pede o cálculo.
- **Context:** [CalculadoraDeFrete](src/BrTransportes.Infrastructure/Pattern/Context/CalculadoraDeFrete.cs), que recebe a estratégia no construtor e pode trocá-la com `Usar`.
- **Interface do Context:** [IFreteContext](src/BrTransportes.Infrastructure/Pattern/Context/Interfaces/IContext.cs), com `Usar` e `CalcularFrete`.
- **Strategy:** [IFreteStrategy](src/BrTransportes.Infrastructure/Pattern/Strategies/Interfaces/IStrategy.cs), com o método `Calcular`.
- **Concrete Strategies:** [FreteExpresso](src/BrTransportes.Infrastructure/Pattern/Strategies/FreteExpresso.cs), [FreteNormal](src/BrTransportes.Infrastructure/Pattern/Strategies/FreteNormal.cs) e [RetirarNoLocal](src/BrTransportes.Infrastructure/Pattern/Strategies/RetirarNoLocal.cs).
- **Dados do fluxo:** [OrcamentoFreteDTO](src/BrTransportes.Application/DTOs/OrcamentoFreteDTO.cs), com `Peso` e `Distancia`.

## Execução

O projeto usa o .NET 10. Na pasta `Strategy_Pattern`, execute:

```bash
dotnet run --project src/BrTransportes.Api
```

Envie um pedido para `POST http://localhost:5066/v1/calcular/frete` com um corpo JSON como:

```json
{
  "peso": 4,
  "distancia": 300
}
```

A resposta é `66.0`, o valor do frete expresso. O arquivo [BrTransportes.Api.http](src/BrTransportes.Api/BrTransportes.Api.http) já tem essa requisição pronta.

## Estado atual

As três estratégias estão escritas, mas a API registra apenas a `FreteExpresso`, então todo pedido é calculado como expresso.

Próximos passos:

- Deixar o cliente informar o tipo de frete na requisição e escolher a estratégia a partir dele.
- Rever a camada das estratégias: elas só fazem conta e não chamam nada externo, então não precisam ficar na Infrastructure.
- Usar a entidade `OrcamentoFrete` no fluxo, que hoje trabalha só com o DTO.
