# Arquitetura

Comecei a separar as soluções em camadas no Observer, gostei do resultado e levei a mesma estrutura para os outros projetos. Cada solução fica dividida em class libraries, numa organização inspirada na Clean Architecture:

- **Core:** os contratos do padrão, os modelos e as regras. Não depende de nenhuma integração externa.
- **Infrastructure:** tudo que conversa com o mundo de fora, como SMTP, Twilio, Slack, Mercado Pago, leitura do sistema operacional e a simulação do banco de dados.
- **Service / Api:** o ponto de entrada. Pode ser um Worker (Windows Service) ou uma API, e só registra as dependências e chama o que está no Core e na Infrastructure.

A dependência vai sempre no mesmo sentido: **Service/Api → Infrastructure → Core**. Assim consigo trocar uma integração ou o ponto de entrada sem mexer no padrão. O Observer mostra bem essa flexibilidade: o mesmo Core roda tanto no Console quanto no Windows Service.
