# O que cada projeto me ensinou

Este projeto abre espaço para aprendizado de demais tecnologias.

- O [Builder Pattern](../Builder_Pattern/) trabalha com uma integração com DTOs em modelo de arquivo texto específico e consigo explorar a tratativa de criação de string no C# 11.0.

- O [Factory Method Pattern](../FactoryMethod_Pattern/) trabalha com uma modularização de integrações com foco na integração do Mercado Pago, fazendo o consumo da API e do WebHook. Utilizo uma arquitetura de recebimento centralizada, mas que é flexível para a tratativa do produto, no caso, o pagamento.

- O [Decorator Pattern](../Decorator_Pattern/) trabalha diretamente com diferentes integrações de mensageria, visando criar um padrão de transmissão flexível com base em opções pré-configuradas.

- O [Facade Pattern](../Facade_Pattern/) junta as etapas de finalizar um pedido (estoque, pagamento, envio e notificação) atrás de uma única interface. Aproveitei para praticar injeção de dependência na Minimal API e entender quando usar Singleton e quando usar Scoped.

- O [Observer Pattern](../Observer_Pattern/) monitora o desempenho da máquina (CPU, memória, threads e temperatura). Com ele estou praticando a separação da solução em Core, Infrastructure e Service, e rodando o mesmo código tanto em console quanto como Windows Service.
