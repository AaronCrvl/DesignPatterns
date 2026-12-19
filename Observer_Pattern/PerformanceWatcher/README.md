# Observer Pattern - Monitorando o desempenho da máquina

## Referências

- [Observer Pattern - Refactoring Guru](https://refactoring.guru/design-patterns/observer)
- [Worker Services no .NET (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/extensions/workers)
- [Criar um Windows Service com BackgroundService (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/extensions/windows-service)
- [PerformanceCounter (Microsoft Learn)](https://learn.microsoft.com/dotnet/api/system.diagnostics.performancecounter)
- [Métricas com System.Diagnostics.Metrics (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation)

## Diagrama de Classes do Observer

![Diagrama de classes do Observer Pattern](image.png)

O diagrama representa os monitores como Subjects que implementam `ISubject`. Cada monitor depende apenas de `IMetrics<T>` para obter a leitura e notifica os observadores inscritos por meio de `IObserver`.

## Fluxo de execução

![Fluxo do PerformanceWatcher: Worker, monitor, leitura do Windows, notificação, gravação no arquivo e leitura pelo Console](assets/fluxo.gif)

O Service é o único que roda o ciclo: a cada tick do Worker, o monitor pede a leitura à Infra, guarda o resultado e notifica o `FileObserver`, que grava uma linha no arquivo de log. O Console é outro programa e apenas lê as linhas novas desse arquivo.

## Objetivo

O Observer Pattern é um padrão comportamental que define uma relação de um para muitos entre objetos: quando o objeto observado (Subject) muda de estado, todos os seus observadores (Observers) são notificados automaticamente.

O Subject não conhece os detalhes de quem o observa, apenas um contrato comum. Assim, novos comportamentos podem ser adicionados registrando novos observadores, sem alterar quem gera os eventos.

Neste projeto, utilizo o Observer para monitorar o desempenho da máquina, como uso de CPU, memória disponível e temperatura dos sensores. Os monitores coletam as leituras e notificam os observadores, que decidem o que fazer com cada uma: exibir no console, registrar em arquivo ou emitir alertas.

## Como funciona

Cada monitor consulta periodicamente uma métrica da máquina e, a cada nova leitura, notifica os observadores inscritos. Cada observador tem uma única responsabilidade e não conhece os demais.

A solução está dividida em projetos:

- **[PerformanceWatcher.Core](src/PerformanceWatcher.Core):** contratos do padrão (`ISubject`, `IObserver`, `IMetrics<T>`), monitores e modelos de leitura. Não depende de APIs do Windows nem da Infrastructure.
- **[PerformanceWatcher.Infrastructure](src/PerformanceWatcher.Infrastructure):** leitura das métricas do sistema operacional com `PerformanceCounter` e o `FileObserver`, que grava as leituras em arquivo.
- **[PerformanceWatcher.Service](src/PerformanceWatcher.Service):** Windows Service que executa o ciclo em segundo plano. O `Worker` usa um `PeriodicTimer` de 5 segundos para acionar os monitores.
- **[PerformanceWatcher.Console](src/PerformanceWatcher.Console):** aplicação complementar que lê o arquivo gerado pelo Service e exibe as leituras novas no terminal.

Um Windows Service não possui terminal, por isso o Service e o Console se comunicam pelo arquivo: o Service grava e o Console lê. O arquivo é aberto com `FileShare.ReadWrite`, permitindo que os dois programas o acessem ao mesmo tempo.

A Infrastructure implementa os contratos do Core, e não o contrário. Assim, o Core pode ser testado em qualquer sistema operacional, bastando substituir os leitores por implementações falsas de `IMetrics<T>`.

## Objetos do padrão no projeto

- **Subject:** [ISubject](src/PerformanceWatcher.Core/Pattern/Interfaces/ISubject.cs), com `Attach`, `Detach` e `Notify`.
- **Concrete Subjects:** [CpuMonitor](src/PerformanceWatcher.Core/Pattern/Subjects/CpuMonitor.cs), [MemoryMonitor](src/PerformanceWatcher.Core/Pattern/Subjects/MemoryMonitor.cs) e [TemperatureMonitor](src/PerformanceWatcher.Core/Pattern/Subjects/TemperatureMonitor.cs). Cada um guarda a última leitura em `LastReading` e notifica os observadores.
- **Observer:** [IObserver](src/PerformanceWatcher.Core/Pattern/Interfaces/IObserver.cs), com o método `Update`.
- **Concrete Observers:** [FileObserver](src/PerformanceWatcher.Infrastructure/Observers/FileObserver.cs), que grava uma linha por leitura no arquivo de log.
- **Fonte das leituras:** [`IMetrics<T>`](src/PerformanceWatcher.Core/Pattern/Interfaces/IMetrics.cs), implementada por `WindowsCpuMetrics`, `WindowsMemoryMetrics` e `WindowsTemperatureMetrics`.
- **Dados do fluxo:** [CpuReading](src/PerformanceWatcher.Core/Models/CpuReading.cs), [MemoryReading](src/PerformanceWatcher.Core/Models/MemoryReading.cs) e [TemperatureReading](src/PerformanceWatcher.Core/Models/TemperatureReading.cs), declarados como `record`.

## Execução

A leitura das métricas usa APIs exclusivas do Windows.

Na pasta `PerformanceWatcher`, execute o serviço como aplicação de console:

```bash
dotnet run --project src/PerformanceWatcher.Service
```

Para instalar como Windows Service, publique o projeto e registre o executável (em um terminal como administrador):

```powershell
dotnet publish src/PerformanceWatcher.Service -c Release -o C:\PerformanceWatcher
sc.exe create PerformanceWatcher binPath= "C:\PerformanceWatcher\PerformanceWatcher.Service.exe"
sc.exe start PerformanceWatcher
```

Com o serviço em execução, acompanhe as leituras pelo Console:

```bash
dotnet run --project src/PerformanceWatcher.Console
```

## Estado atual

O fluxo principal está implementado: o Service aciona os monitores de CPU e memória, que notificam o `FileObserver`.

Próximos passos:

- Implementar a leitura de temperatura com `LibreHardwareMonitorLib`, que exige execução como administrador.
- Implementar o Console como leitor do arquivo de log.
- Definir um caminho absoluto para o log (por exemplo, `C:\ProgramData\PerformanceWatcher`), já que um Windows Service executa a partir de `C:\Windows\System32`.
- Adicionar testes unitários dos monitores com implementações falsas de `IMetrics<T>`.
