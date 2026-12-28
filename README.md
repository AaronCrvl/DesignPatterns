# DesignPatterns

Projetos práticos em C# para dominar os padrões de projeto, cada um aplicado num cenário real de integração: nota fiscal, pagamentos, mensageria, pedidos, monitoramento e fretes.

**C# · .NET 8 e 10 · Minimal API · Worker Service · Clean Architecture · Injeção de dependência**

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
