# Observer Pattern - Monitorando o desempenho da máquina

## Referências:
- _A definir._

## Diagrama de Classes do Observer

![Diagrama de classes do Observer Pattern](image.png)

## Objetivo

O Observer Pattern é um padrão comportamental que define uma relação de um para muitos entre objetos: quando o objeto observado (Subject) muda de estado, todos os seus observadores (Observers) são notificados automaticamente.

O Subject não conhece os detalhes de quem o observa, apenas um contrato comum. Assim, novos comportamentos podem ser adicionados registrando novos observadores, sem alterar quem gera os eventos.

Neste projeto, utilizo o Observer para monitorar o desempenho da máquina, como uso de CPU, memória disponível, quantidade de threads e temperatura dos sensores. Os monitores coletam as leituras e notificam os observadores, que decidem o que fazer com cada uma: exibir no console, registrar em arquivo ou emitir alertas.

## Como funciona

Cada monitor consulta periodicamente uma métrica da máquina e, a cada nova leitura, notifica os observadores inscritos. Cada observador tem uma única responsabilidade e não conhece os demais.

A solução está dividida em projetos:

- **[PerformanceWatcher.Core](src/PerformanceWatcher.Core):** contratos do padrão, monitores, observadores e modelos. Não depende de APIs do Windows.
- **[PerformanceWatcher.Infrastructure](src/PerformanceWatcher.Infrastructure):** leitura das métricas do sistema operacional, usando `PerformanceCounter` e `LibreHardwareMonitorLib`.
- **[PerformanceWatcher.Console](src/PerformanceWatcher.Console):** execução em console, com exibição das leituras em tempo real.
- **[PerformanceWatcher.Service](src/PerformanceWatcher.Service):** execução como Windows Service, em segundo plano.

Os pontos de entrada (Console e Service) usam os mesmos monitores e mudam apenas os observadores registrados.

## Objetos do padrão no projeto

- **Subject:** _A definir._
- **Concrete Subjects:** _A definir._
- **Observer:** _A definir._
- **Concrete Observers:** _A definir._

## Execução

Na pasta `PerformanceWatcher`, execute:

```bash
dotnet run --project src/PerformanceWatcher.Console
```

Para executar o serviço como aplicação de console:

```bash
dotnet run --project src/PerformanceWatcher.Service
```

A leitura de temperatura pelo `LibreHardwareMonitorLib` exige execução como administrador.

## Estado atual

A estrutura da solução foi criada, mas os monitores e observadores ainda não foram implementados.
