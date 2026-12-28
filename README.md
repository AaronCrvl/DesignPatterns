# DesignPatterns

Projetos práticos em C# para dominar os padrões de projeto, cada um aplicado num cenário real de integração: nota fiscal, pagamentos, mensageria, pedidos, monitoramento e fretes.

**C# · .NET 8 e 10 · Minimal API · Worker Service · Clean Architecture · Injeção de dependência**

## Ebook: Design Patterns na prática

<p align="center">
  <a href="docs/ebook/design-patterns-na-pratica.pdf"><img src="docs/ebook/previas/capa.png" alt="Capa do ebook Design Patterns na prática, com um símbolo para cada padrão" width="300"></a>
</p>

<p align="center">
  Os padrões deste repositório explicados com o meu código: o conceito, as decisões, os erros e as correções.
</p>

| Arquivo | Para quem | Intuito |
|---|---|---|
| **[PDF, 59 páginas](docs/ebook/design-patterns-na-pratica.pdf)** | Quem quer estudar | Material educativo: explica cada padrão, com diagramas e fluxos, e depois mostra a aplicação no projeto. |
| **[Markdown](docs/ebook/design-patterns-na-pratica.md)** | Quem programa com IA | Contexto para colar em um prompt ou salvar como skill: ensina à IA os conceitos, as boas práticas, os erros cometidos e as confusões comuns. |

<table align="center">
  <tr>
    <td><a href="docs/ebook/design-patterns-na-pratica.pdf"><img src="docs/ebook/previas/previa-1.png" alt="Página que explica o Decorator, com o exemplo do café em camadas"></a></td>
    <td><a href="docs/ebook/design-patterns-na-pratica.pdf"><img src="docs/ebook/previas/previa-2.png" alt="Página do Facade com o fluxo do pedido, do caminho feliz às compensações"></a></td>
    <td><a href="docs/ebook/design-patterns-na-pratica.pdf"><img src="docs/ebook/previas/previa-3.png" alt="Página de revisão do Decorator, com o antes e o depois da correção"></a></td>
  </tr>
  <tr>
    <td align="center">O conceito antes do código</td>
    <td align="center">O fluxo de cada projeto</td>
    <td align="center">O erro e a correção</td>
  </tr>
</table>

## Projetos

| Pattern | Tipo | Cenário | Destaques |
|---|---|---|---|
| [Builder](Builder_Pattern/NFSeNacional/README.md) | Criacional | Processar uma NFSe Nacional | DTOs em arquivo texto, strings no C# 11 |
| [Factory Method](FactoryMethod_Pattern/FabricaDePagamentos/README.md) | Criacional | Criar pagamentos | API e Webhook do Mercado Pago |
| [Decorator](Decorator_Pattern/ServicoRedirecionamentoSMTP/README.MD) | Estrutural | Enviar mensagens | SMTP, SMS, WhatsApp e Slack combinados |
| [Facade](Facade_Pattern/README.md) | Estrutural | Finalizar pedidos | Minimal API, Singleton × Scoped |
| [Observer](Observer_Pattern/PerformanceWatcher/README.md) | Comportamental | Monitorar a máquina | Mesmo Core em Console e Windows Service|
| [Strategy](Strategy_Pattern/README.md) | Comportamental | Calcular fretes | Uma classe por regra, Minimal API no .NET 10 |

## Arquitetura

Cada solução é separada em **Core → Infrastructure → Service/Api**. O padrão fica isolado no Core, e as integrações externas ficam na Infrastructure, então dá para trocar uma integração ou o ponto de entrada sem mexer no padrão. O Strategy usa uma variação, com Domain e Application no lugar do Core e o padrão ainda na Infrastructure. Detalhes em [docs/arquitetura.md](docs/arquitetura.md).

## Por que

Design patterns não era um dos meus pontos fortes, então decidi mudar isso praticando cada padrão em cenários reais, inspirados em integrações abertas. As integrações não estão conectadas a serviços reais, mas servem de How-To.

## Mais

- [O que cada projeto me ensinou](docs/aprendizados.md)
- [Uso de IA no projeto](docs/uso-de-ia.md): pair programming, com a IA na documentação e na revisão.
