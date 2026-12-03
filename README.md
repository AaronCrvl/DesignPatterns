# DesignPatterns

Design patterns não era um dos meus pontos fortes, então decidi mudar isso criando projetos com cenários reais para praticar cada um dos sete patterns que já estudei. Cada pattern tem seu próprio projeto, onde trabalho sua arquitetura na prática.

Os projetos são inspirados em exemplos de um módulo de integração aberta e nas documentações que encontrei.

Estes projetos não são implementações ativas das integrações. Usei essas integrações como referência para criar cenários de implementação. Se eu for integrar com alguma delas, este material também pode servir como um bom How-To!

> Até aqui trabalhei com padrões criacionais (Builder e Factory Method) e estruturais (Decorator e Facade). Agora estou entrando nos **padrões comportamentais**, começando pelo Observer.

## Organização dos projetos

Comecei a separar as soluções em camadas no Observer, gostei do resultado e levei a mesma estrutura para os outros projetos. Cada solução fica dividida em class libraries, numa organização inspirada na Clean Architecture:

- **Core:** os contratos do padrão, os modelos e as regras. Não depende de nenhuma integração externa.
- **Infrastructure:** tudo que conversa com o mundo de fora, como SMTP, Twilio, Slack, Mercado Pago, leitura do sistema operacional e a simulação do banco de dados.
- **Service / Api:** o ponto de entrada. Pode ser um Worker (Windows Service) ou uma API, e só registra as dependências e chama o que está no Core e na Infrastructure.

A dependência vai sempre no mesmo sentido: **Service/Api → Infrastructure → Core**. Assim consigo trocar uma integração ou o ponto de entrada sem mexer no padrão. O Observer mostra bem essa flexibilidade: o mesmo Core roda tanto no Console quanto no Windows Service.

## Projetos Trabalhados

- [Builder Pattern - Processando uma NFSe Nacional](Builder_Pattern/NFSeNacional/README.md)
- [Factory Method Pattern - Criando pagamentos](FactoryMethod_Pattern/FabricaDePagamentos/README.md)
- [Decorator Pattern - Gerenciando envio de mensagens (SMTP, SMS, WhatsApp, etc..)](Decorator_Pattern/ServicoRedirecionamentoSMTP/README.MD)
- [Facade Pattern - Finalizando pedidos](Facade_Pattern/README.md)
- [Observer Pattern - Monitorando o desempenho da máquina](Observer_Pattern/PerformanceWatcher/README.md) (IN PROGRESS)

## Objetivos Secundários e Relevantes

Este projeto abre espaço para aprendizado de demais tecnologias.

- O [Builder Pattern](Builder_Pattern/) trabalha com uma integração com DTOs em modelo de arquivo texto específico e consigo explorar a tratativa de criação de string no C# 11.0.

- O [Factory Method Pattern](FactoryMethod_Pattern/) trabalha com uma modularização de integrações com foco na integração do Mercado Pago, fazendo o consumo da API e do WebHook. Utilizo uma arquitetura de recebimento centralizada, mas que é flexível para a tratativa do produto, no caso, o pagamento.

- O [Decorator Pattern](Decorator_Pattern/) trabalha diretamente com diferentes integrações de mensageria, visando criar um padrão de transmissão flexível com base em opções pré-configuradas.

- O [Facade Pattern](Facade_Pattern/) junta as etapas de finalizar um pedido (estoque, pagamento, envio e notificação) atrás de uma única interface. Aproveitei para praticar injeção de dependência na Minimal API e entender quando usar Singleton e quando usar Scoped.

- O [Observer Pattern](Observer_Pattern/) monitora o desempenho da máquina (CPU, memória, threads e temperatura). Com ele estou praticando a separação da solução em Core, Infrastructure e Service, e rodando o mesmo código tanto em console quanto como Windows Service.

## Uso de IA no projeto

A arquitetura, as decisões de design e a implementação dos patterns são minhas. Usei IA como ferramenta de apoio, principalmente na **documentação** e na **revisão de código**, trabalhando no formato de **pair programming**: eu conduzo o desenvolvimento e uso a IA como um par para questionar decisões, revisar o que escrevi e apontar melhorias.

Toda sugestão passa pela minha análise antes de entrar no projeto. Para mim, a IA serve para lapidar o trabalho e acelerar o aprendizado, não para substituir o entendimento do que está sendo construído.
