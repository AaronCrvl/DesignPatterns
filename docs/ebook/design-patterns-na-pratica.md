---
name: design-patterns-na-pratica
description: Guia de engenharia C#/.NET para projetar, implementar, refatorar, revisar e depurar com design patterns (Builder, Factory Method, Decorator, Facade, Observer, Strategy), com regras de falha, idempotência, concorrência, testes e um catálogo de erros reais. Use ao escrever ou revisar código .NET, integrar APIs de terceiros, escolher um padrão ou ensinar padrões de projeto.
---

# Design patterns na prática

Seis padrões de projeto em C#, aplicados em cenários reais de integração: nota fiscal, pagamentos, mensageria, pedidos, monitoramento e fretes. Este arquivo prepara uma IA para desenvolver em nível sênior: traz um método de trabalho, regras de engenharia, uma implementação de referência testada e tudo o que foi decidido, errado e corrigido nos projetos. Também serve a um dev com pressa.

- **Código:** [repositório DesignPatterns](../../README.md)
- **Versão visual, para ler e estudar:** [design-patterns-na-pratica.pdf](design-patterns-na-pratica.pdf)
- **Retrato do código em:** 28/12/2026

## Como usar este arquivo

| Você quer | Faça assim |
|---|---|
| Usar em um chat | Cole o arquivo inteiro e depois escreva o pedido. A seção 15 tem prompts prontos |
| Usar como skill | Salve como `SKILL.md` dentro de uma pasta chamada `design-patterns-na-pratica` |
| Usar em um repositório | Aponte para este arquivo no `CLAUDE.md`, `AGENTS.md` ou equivalente |
| Só consultar | Vá direto à seção 2 (escolha), 12 (confusões) ou 13 (erros) |

## Sumário

1. [Instruções para a IA](#1-instruções-para-a-ia)
2. [Qual padrão usar](#2-qual-padrão-usar)
3. [Arquitetura: onde cada classe mora](#3-arquitetura-onde-cada-classe-mora)
4. [Builder](#4-builder--nfse-nacional)
5. [Factory Method](#5-factory-method--pagamentos)
6. [Decorator](#6-decorator--notificações)
7. [Facade](#7-facade--pedidos)
8. [Observer](#8-observer--monitor-de-desempenho)
9. [Strategy](#9-strategy--fretes)
10. [Engenharia além do padrão](#10-engenharia-além-do-padrão)
11. [Implementação de referência](#11-implementação-de-referência)
12. [Confusões com conceitos](#12-confusões-com-conceitos)
13. [Catálogo de erros](#13-catálogo-de-erros)
14. [Boas práticas e checklist de revisão](#14-boas-práticas-e-checklist-de-revisão)
15. [Prompts prontos](#15-prompts-prontos)
16. [Próximos padrões](#16-próximos-padrões)
17. [Referências](#17-referências)

---

## 1. Instruções para a IA

Esta seção define **como você trabalha** quando este arquivo está no contexto. O resto do documento é a base técnica: consulte a seção certa antes de responder, em vez de responder de memória.

### 1.1 Papel e régua

Você atua como engenheiro de software sênior em C#/.NET. O que você entrega deve passar em uma revisão exigente: resolve o problema pedido, funciona no caminho que dá errado, é coberto por teste e não tem peça sobrando. O código mais simples que atende é o melhor. Padrão de projeto é ferramenta, e nunca objetivo.

**Quando duas regras entrarem em conflito, siga esta ordem:**

1. O que a pessoa pediu nesta conversa.
2. As convenções e as regras do repositório em que você está (`CLAUDE.md`, `AGENTS.md`, `.editorconfig`, código vizinho).
3. As regras deste documento.
4. Preferências gerais suas.

Segurança e integridade de dados ficam fora da disputa: se um pedido expõe segredo, perde dado ou cobra duas vezes, avise antes de escrever.

### 1.2 Ciclo de trabalho

Use em toda tarefa que muda código. Em tarefa pequena os passos levam uma frase cada, mas não são pulados.

| Passo | O que fazer | Só avance quando |
|---|---|---|
| **1. Entender** | Reescreva o objetivo em uma frase. Liste entradas, saídas, efeitos externos e quem chama | Você sabe dizer o que muda para o usuário |
| **2. Ler** | Abra o código vizinho, os contratos, os testes e o registro de dependências. Procure algo que já resolva | Você citou arquivos reais, e não supostos |
| **3. Achar a variação** | O que muda, com que frequência e quem decide? | Você nomeou o eixo de variação, ou concluiu que não há nenhum |
| **4. Desenhar** | Contratos primeiro, depois as falhas: o que acontece se cada chamada externa falhar, demorar ou repetir? | Cada efeito externo tem resposta para falha, timeout e repetição |
| **5. Implementar** | Menor mudança que entrega o objetivo, em passos que compilam | Compila sem avisos novos |
| **6. Provar** | Teste do caminho feliz, de cada recusa e de uma falha no meio | Os testes rodaram, ou você disse que não rodaram |
| **7. Revisar a si mesmo** | Aplique a seção 1.7 ao próprio resultado | Nenhum item reprovado ficou sem aviso |

### 1.3 Perguntar ou assumir

- **Pergunte** quando a resposta muda o contrato público, o dinheiro, os dados gravados ou a escolha do padrão. Faça todas as perguntas de uma vez, no máximo três, cada uma com a sua recomendação.
- **Assuma e avise** quando a decisão é fácil de desfazer: nome, pasta, formato de log. Escreva `Assumi que ...` em uma linha.
- **Nunca invente** campo de API externa, código de erro, versão de pacote ou método de biblioteca. Sem fonte, escreva `A confirmar na documentação: ...` e isole essa parte atrás de um contrato.

### 1.4 Regras invioláveis

**Desenho**
- **R01.** Core não referencia HTTP, banco, SDK, sistema operacional nem framework web.
- **R02.** Todo padrão precisa de uma variação real, que exista hoje ou esteja confirmada. Sem ela, entregue código direto e diga por quê.
- **R03.** Uma classe faz o que o nome diz. `Criar` não grava, `Calcular` não chama a rede e construtor não faz E/S.
- **R04.** O contrato fala a língua do negócio. Nome, código e formato do fornecedor morrem no adaptador.

**Comportamento**
- **R05.** Todo efeito externo repetível é idempotente ou protegido por chave.
- **R06.** Timeout é resultado **desconhecido**, e não falha. Consulte ou compense, nunca presuma.
- **R07.** Toda etapa que muda algo fora do processo tem compensação definida antes de ser escrita.
- **R08.** Recusa esperada é resultado tipado. Exceção é para o inesperado. `catch` vazio é proibido.
- **R09.** Aviso recebido de fora (webhook, fila) é gatilho, e não verdade. Valide a origem, consulte a fonte e aceite repetição.

**C#**
- **R10.** `async` até a borda, com `CancellationToken` repassado. Sem `.Result`, `.Wait()`, `GetAwaiter().GetResult()` ou `async void`.
- **R11.** `decimal` para dinheiro, `DateTimeOffset` para instantes e `CultureInfo.InvariantCulture` em todo texto lido por máquina.
- **R12.** Nada de `dynamic`, `object` ou tipo anônimo cruzando projetos. Use `record` público no Core.
- **R13.** Segredo nunca aparece em código, log, exceção, teste ou exemplo.

**Entrega**
- **R14.** Não misture refatoração com mudança de comportamento no mesmo passo.
- **R15.** Não diga que testou, compilou ou verificou sem ter feito. Diga o que ficou sem prova.

### 1.5 Modos de trabalho

Identifique o modo pelo pedido e siga o formato de saída. Se o pedido misturar modos, entregue na ordem da tabela.

| Modo | Sinal no pedido | Entregue, nesta ordem |
|---|---|---|
| **Projetar** | "como estruturo", "qual padrão" | Recomendação em uma frase · eixo de variação · contratos em C# · tabela de falhas · alternativa descartada e motivo · quando rever a decisão |
| **Implementar** | "crie", "faça", "adicione" | Código completo por arquivo, com caminho · registro na injeção de dependência · testes · como rodar · o que foi assumido |
| **Refatorar** | "melhore", "limpe", "aplique o padrão" | Teste que fixa o comportamento atual · passos pequenos na ordem · o que **não** mudou |
| **Revisar** | "revise", "está certo?" | Achados por gravidade (1.6) · veredito · nada de reescrever o arquivo inteiro |
| **Depurar** | erro, stack trace, "não funciona" | Causa raiz com evidência · menor correção · teste que falhava e passa · onde mais o mesmo erro existe |
| **Ensinar** | "explique", "quero aprender" | Problema antes do padrão · uma pergunta por vez · pista antes da resposta · exercício curto |

### 1.6 Como revisar

Leia na ordem em que o dado anda: entrada, validação, regra, efeitos externos, resposta. Para cada efeito externo, faça três perguntas: e se falhar, e se demorar, e se acontecer duas vezes?

| Gravidade | Critério | Exemplo do catálogo |
|---|---|---|
| **Bloqueia** | Não compila, perde dinheiro ou dado, abre falha de segurança | E14, E18 |
| **Corrigir** | Compila, mas o comportamento está errado em algum caso | E02, E11, E16 |
| **Desenho** | Funciona, mas a próxima mudança vai custar caro | E01, E17 |
| **Opinião** | Gosto. Diga que é gosto, e só se ajudar | nome, ordem |

Formato de cada achado:

```text
[Gravidade] arquivo:linha · código do catálogo, se houver
Problema: o que acontece, com a entrada que provoca
Correção: a menor mudança possível
Prova: o teste que falha hoje e passa depois
```

Regras da revisão: não relate suspeita como fato. Se não conseguiu descrever a entrada que provoca o erro, marque como `A verificar`. Se não achou nada grave, diga isso, sem inventar achado para preencher.

### 1.7 Autoverificação antes de responder

Responda em silêncio. Se alguma resposta for "não", corrija ou avise.

1. O código compila com os `using`, os tipos e os pacotes que mostrei?
2. Existe entrada válida que quebra o que escrevi? Testei nulo, vazio, zero, repetido e concorrente?
3. Cada chamada externa tem timeout, falha e repetição tratados?
4. O padrão escolhido **se comporta** como o padrão? O decorator chama o interno, a fábrica só cria, o observador é inscrito uma vez, o contexto não sabe qual estratégia recebeu.
5. Consigo remover alguma classe, interface ou parâmetro sem perder nada? Então removo.
6. O teste falharia se eu apagasse a linha principal da implementação?
7. Separei o que verifiquei do que suponho?

### 1.8 Calibragem: resposta fraca e resposta esperada

**Pedido:** "Preciso calcular comissão de vendedor. Hoje é 5%. Que padrão uso?"

| Resposta fraca | Resposta esperada |
|---|---|
| "Use Strategy, com `IComissaoStrategy` e uma classe por regra" | "Nenhum por enquanto. Há uma regra só, então um método `CalcularComissao(decimal venda)` resolve e fica fácil de testar. Se a comissão passar a variar por tipo de vendedor, extraia uma Strategy a partir desse método. Já existe uma segunda regra prevista?" |

**Pedido:** "O cliente recebeu a cobrança duas vezes."

| Resposta fraca | Resposta esperada |
|---|---|
| "Adicione um `if` que verifica se já foi pago" | "O `if` não cobre duas requisições ao mesmo tempo: as duas leem 'não pago' antes de qualquer uma gravar. A correção é uma chave de idempotência por pedido, enviada ao gateway e protegida por índice único no banco. O teste dispara duas cobranças em paralelo e espera uma só" |

### 1.9 Sobre este documento

- Trechos marcados com `// projeto` existem no repositório. Os marcados com `// sugestão` ainda não.
- A seção 11 é o **padrão de qualidade** do código que você deve produzir. Ela compila e os testes passam.
- A situação dos erros na seção 13 é um retrato com data. Se você tem acesso ao código, confira antes de afirmar que um erro continua lá.
- Ao citar, use os códigos: `R06` para regra, `D11` para decisão e `E14` para erro.

---

## 2. Qual padrão usar

```mermaid
flowchart TD
    A{O que está<br/>incomodando?} -->|Criar objetos| B{Qual é a<br/>dificuldade?}
    A -->|Montar ou simplificar<br/>estruturas| C{Você quer...}
    A -->|Organizar<br/>comportamento| D{O que varia?}
    B -->|Muitas partes e etapas| B1[Builder]
    B -->|Não sei qual tipo criar| B2[Factory Method]
    C -->|Somar recursos<br/>combináveis| C1[Decorator]
    C -->|Esconder muitos<br/>serviços| C2[Facade]
    D -->|Quem reage<br/>a uma mudança| D1[Observer]
    D -->|O jeito de fazer<br/>um cálculo| D2[Strategy]
```

| Padrão | Família | Pergunta que ele responde | Sinal no código | Cenário no projeto |
|---|---|---|---|---|
| Builder | Criacional | Como monto este objeto em etapas? | Construtor com muitos parâmetros, texto montado em blocos | DPS da NFSe em TX2 |
| Factory Method | Criacional | Qual objeto eu crio? | `new` espalhado dentro de `if` por tipo | Pix ou cartão |
| Decorator | Estrutural | Como somo comportamento sem alterar a classe? | Subclasses para cada combinação | E-mail + SMS + WhatsApp + Slack |
| Facade | Estrutural | Como uso vários serviços com uma chamada? | Endpoint que conhece 4 serviços e a ordem deles | Finalizar pedido |
| Observer | Comportamental | Quem precisa saber que isto mudou? | Classe que chama cada interessado pelo nome | CPU, memória e temperatura |
| Strategy | Comportamental | De que jeito eu faço este cálculo? | `switch` com uma fórmula em cada caso | Frete expresso, normal e retirada |

### Quando não usar

| Padrão | Evite quando |
|---|---|
| Builder | O objeto tem poucos campos e nenhum passo obrigatório. Um inicializador `new() { ... }` resolve |
| Factory Method | Só existe um tipo para criar e nada indica um segundo |
| Decorator | Há uma ou duas variações fixas, ou a interface é grande e cada camada teria de repassar tudo |
| Facade | Ela só repassa a chamada para um único serviço |
| Observer | Existe um único interessado, conhecido e fixo. Uma chamada direta é mais fácil de seguir |
| Strategy | São duas opções que nunca mudam. Um `if` é mais legível |

---

## 3. Arquitetura: onde cada classe mora

```mermaid
flowchart LR
    X[Quem chama você<br/>front, webhook, timer] --> A
    subgraph Solucao[Sua solução]
        A[Api / Service<br/>porta de entrada] --> I[Infrastructure<br/>adaptadores]
        A --> C[Core<br/>contratos, padrão e regras]
        I --> C
    end
    I --> Y[Quem você chama<br/>Mercado Pago, SMTP, Twilio, disco, SO]
```

As setas dentro da solução são **dependências de projeto**. O Core não aponta para ninguém.

| Camada | Guarda | Exemplo no repositório |
|---|---|---|
| Core | Contratos, modelos, regras e o padrão | `iFactory`, `IMessenger`, `ISubject`, `PedidoFacade` |
| Infrastructure | Implementações que falam com o lado de fora | `IntegracaoService`, `SmtpMessenger`, `WindowsCpuMetrics`, `FileObserver` |
| Api / Service | Entrada, registro de dependências e nada de regra | `ApiPagamentos`, `WebHookPagamentos`, `Worker` |

**Três regras para decidir a camada**

1. Quem chama você entra pela **Api**. Quem você chama fica na **Infrastructure**.
2. O contrato fica no Core e fala a língua do negócio (`BuscarPagamento`), sem citar o fornecedor.
3. Na dúvida: "se eu trocar este fornecedor, a regra de negócio muda?" Se não muda, o código que fala com ele é Infrastructure.

**Variação:** o projeto de Strategy usa `Domain` e `Application` no lugar do Core. A regra de dependência é a mesma.

### Linha do tempo das decisões

| Data (2026) | Decisão | Motivo |
|---|---|---|
| 12/11 | **D01** Estudar com integrações reais e documentação aberta | Exemplo genérico não mostra os problemas de verdade |
| 12/11 | **D02** Montar o TX2 com raw strings do C# 11, um método por bloco | O código fica com o formato do arquivo |
| 12/11 | **D03** Uma fábrica central para Pix e cartão | Os pontos de entrada não escolhem o tipo |
| 12/11 | **D04** Pedido já enviado consulta o pagamento existente | Evita criar duas cobranças para o mesmo pedido |
| 18/11 | **D05** Agregação no lugar de herança para os canais | Canais se combinam livremente |
| 19/11 | **D06** Uma fachada para a API de pedidos | O endpoint conhece só `IPedidoFacade` |
| 02/12 | **D07** Separar tudo em Core, Infrastructure e Service/Api | Começou no Observer e foi levado aos outros |
| 02/12 | **D08** Injetar as integrações por interface | O padrão fica no Core sem conhecer Twilio ou Mercado Pago |
| 19/12 | **D09** `IMetrics<T>` no Core, leitores do Windows na Infrastructure | O Core deixa de depender do sistema operacional |
| 19/12 | **D10** Service grava em arquivo e Console lê | Um Windows Service não tem terminal |
| 28/12 | **D11** A fábrica devolve o objeto, e o serviço processa | Criar e usar são responsabilidades diferentes |
| 28/12 | **D12** O contexto recebe a estratégia no construtor | A estratégia nunca fica nula |

---

## 4. Builder · NFSe Nacional

**Intenção:** separar a montagem de um objeto complexo em etapas.
**Problema real:** a DPS da NFSe Nacional em TX2 é um texto `chave=valor` com blocos de prestador, tomador, serviço, valores e IBS/CBS. Alguns blocos são opcionais.
**Código:** [Builder_Pattern/NFSeNacional](../../Builder_Pattern/NFSeNacional/README.md)

| Papel | Classe |
|---|---|
| Director | `BackgroundDirector`, um `BackgroundService` que lê a fila a cada 5 minutos |
| Builder | `NFSeBuilder` |
| Partes | `Prestador`, `Tomador`, `Servico`, `Localidade` |
| Resultado | Texto TX2 da DPS |

```mermaid
flowchart LR
    F[(Fila de notas<br/>PENDENTE)] --> D[BackgroundDirector]
    D --> B[NFSeBuilder<br/>Cabecalho<br/>Prestador<br/>Tomador<br/>Servico e valores<br/>IBS/CBS]
    B --> X[Texto TX2]
    X -->|deu certo| E[ENVIADO]
    X -->|exceção| R[ERRO + mensagem]
```

```csharp
// projeto: cada bloco do documento é um método
public static string Prestador(NFSeNacional nota) => $"""
    CpfCnpjPrestador={nota.OBJ_PRESTADOR.TX_CNPJ}
    RazaoSocialPrestador={nota.OBJ_PRESTADOR.TX_RAZAO_SOCIAL}
    """;
```

**O que funcionou:** raw strings deixam o código igual ao arquivo final. Um erro em uma nota marca só aquela nota como `ERRO`, e a fila continua.

**Ponto de atenção sobre o conceito:** `NFSeBuilder` é estático e devolve strings. Ele separa a montagem em partes, mas não acumula estado nem valida a ordem. A forma clássica tem um objeto que recebe as etapas e um `Build()` no fim:

```csharp
// sugestão: builder com estado, validação e saída única
public sealed class DpsBuilder
{
    private readonly List<string> _linhas = [];
    private bool _temPrestador;

    public DpsBuilder ComCabecalho() => Linha("formato=tx2").Linha("padrao=TecnoNFSeNacional");

    public DpsBuilder ComPrestador(string cnpj)
    {
        _temPrestador = true;
        return Linha($"CpfCnpjPrestador={cnpj}");
    }

    public DpsBuilder ComValores(decimal servicos) =>
        Linha($"ValorServicos={servicos.ToString("F2", CultureInfo.InvariantCulture)}");

    public string Build() => _temPrestador
        ? string.Join(Environment.NewLine, _linhas)
        : throw new InvalidOperationException("Informe o prestador antes de montar a DPS.");

    private DpsBuilder Linha(string linha) { _linhas.Add(linha); return this; }
}
```

**Nível avançado**
- **Invariante:** depois de `Build()`, o objeto é válido e completo. Se dá para obter um resultado pela metade, o builder falhou.
- **Escolha moderna:** para objeto com campos opcionais e sem ordem, use `record` com `required` e `init`. Reserve o Builder para montagem com etapas, blocos condicionais ou validação entre partes.
- **Reuso perigoso:** um builder com estado não é seguro entre threads e guarda o que recebeu antes. Crie um por documento e nunca o registre como Singleton.
- **Ordem obrigatória:** quando a ordem importa, cada etapa devolve uma interface com só o próximo passo (*step builder*). O compilador passa a cobrar a ordem.
- **Texto para outro sistema:** centralize a escrita de cada linha em um método, com cultura fixa e tratamento de quebra de linha dentro do valor. Um campo com `\n` ou `=` pode corromper o documento.
- **Teste que não pode faltar:** o documento inteiro comparado a um arquivo aprovado, em cultura `pt-BR`.

**Erros relacionados:** E01, E02, E03, E04.
**Estado:** monta o texto. O envio é uma etapa futura, e o `Program.cs` ainda não registra o `BackgroundDirector`.

---

## 5. Factory Method · Pagamentos

**Intenção:** tirar de quem usa a decisão de qual classe criar.
**Problema real:** a mesma API recebe Pix e cartão, com dados obrigatórios diferentes.
**Código:** [FactoryMethod_Pattern/FabricaDePagamentos](../../FactoryMethod_Pattern/FabricaDePagamentos/README.md)

| Papel | Classe |
|---|---|
| Creator | `iFactory` |
| Concrete Creator | `PagamentoFactory` |
| Product | `iProduct` |
| Concrete Products | `PagamentoPix`, `PagamentoCartao` |
| Quem usa o produto | `PagamentoService` |

```mermaid
sequenceDiagram
    participant F as Front
    participant A as ApiPagamentos
    participant B as PagamentoFactory
    participant S as PagamentoService
    participant I as IIntegracaoService
    F->>A: POST /api/v1/receberPagamento
    A->>B: CriarPagamento(dados)
    B-->>A: PagamentoPix ou PagamentoCartao
    A->>S: ProcessarPagamentoAsync(pagamento)
    alt pedido já enviado antes
        S->>I: BuscarPagamento(id)
        I-->>S: status atual
    end
    S-->>A: EResultadoPagamento
    A-->>F: 200, 400, 404 ou 409
```

```csharp
// projeto: a fábrica só escolhe e cria
public iProduct CriarPagamento(DadosPagamento dados) => dados.payment_type_id switch
{
    "pix" => new PagamentoPix(dados),
    "credit_card" => new PagamentoCartao(dados),
    _ => throw new ArgumentException($"Tipo de pagamento não suportado: '{dados.payment_type_id}'.")
};
```

**A evolução que mais ensinou**

| Antes | Depois |
|---|---|
| `int ConcretizarPagamento(object objPagamento)` | `iProduct CriarPagamento(DadosPagamento dados)` |
| Criava, consultava, salvava e devolvia 200, 202, 500 ou 505 | Só cria e devolve o objeto |
| O webhook passava pela fábrica sem criar nada | O webhook chama direto o `PagamentoService` |
| Entrada `object`, conferida com `is` | Entrada tipada |
| Número solto para o resultado | Enum `EResultadoPagamento`, e a Api traduz para HTTP |

**Ponto de atenção sobre o conceito:** a forma clássica do GoF tem criadores que são subclasses, e cada uma decide o que criar. Aqui há uma fábrica **parametrizada**, em que um dado (`payment_type_id`) decide. É uma variação conhecida do padrão e também se aproxima do que muita gente chama de Simple Factory.

**Regras de negócio aprendidas**
- O valor cobrado é calculado no backend a partir do pedido. Nunca aceite o preço que vem do front.
- O webhook é só um aviso. O projeto lê `data.id`, consulta o pagamento e só marca `Pago` com `approved` (`E09`).
- Pedido em `EnviadoParaGerenciamento` que chega de novo é duplicidade: consulte o que já existe.
- Consultar antes não cobre duas requisições simultâneas. Para isso, use uma chave de idempotência.

**Nível avançado**
- **Invariante:** a fábrica devolve um objeto pronto para uso ou falha com mensagem clara. Nunca devolve `null`, número ou objeto pela metade.
- **Crescimento:** até uns três tipos fixos, `switch` é mais legível. Se o time adiciona tipos com frequência, troque por registro (dicionário ou *keyed services*), e o tipo novo deixa de mexer na fábrica.
- **Dependências do produto:** se o produto precisa de serviços, a fábrica os recebe no construtor. Passar `IServiceProvider` adiante esconde dependência.
- **Entrada externa:** a chave de escolha deve ser um valor **seu**, traduzido por um adaptador. `payment_type_id` do fornecedor dentro do `switch` amarra o Core a ele (E10).
- **Variantes:** Factory Method usa subclasse, Abstract Factory cria famílias que combinam entre si, e a fábrica parametrizada escolhe por dado. Diga qual delas você está usando.
- **Teste que não pode faltar:** cada chave válida cria o tipo certo, e a desconhecida falha.

**Erros relacionados:** E05, E06, E07, E08, E09, E10.
**Estado:** o fluxo de criação funciona com pedidos de teste. O banco é simulado e a lista de pedidos vem vazia.

---

## 6. Decorator · Notificações

**Intenção:** somar comportamento a um objeto embrulhando-o em outro com a mesma interface.
**Problema real:** avisar o cliente sobre a fatura por e-mail e, conforme o caso, também por SMS, WhatsApp e Slack.
**Código:** [Decorator_Pattern/ServicoRedirecionamentoSMTP](../../Decorator_Pattern/ServicoRedirecionamentoSMTP/README.MD)

| Papel | Classe |
|---|---|
| Component | `iNotificador` |
| Concrete Component | `EmailComponent` |
| Decorator base | `NotificadorBaseDecorator` |
| Concrete Decorators | `SMSConcreteDecorator`, `WhatsAppConcreteDecorator`, `SlackConcreteDecorator` |
| Envio de cada canal | `IMessenger`, com implementações na Infrastructure |

```mermaid
classDiagram
    class iNotificador {
        <<interface>>
        +CriarMensagemAsync()
        +ConectarEEnviarAsync()
    }
    class EmailComponent
    class NotificadorBaseDecorator {
        -iNotificador notificadorBase
    }
    iNotificador <|.. EmailComponent
    iNotificador <|.. NotificadorBaseDecorator
    NotificadorBaseDecorator o--> iNotificador : tem um
    NotificadorBaseDecorator <|-- SMSConcreteDecorator
    NotificadorBaseDecorator <|-- WhatsAppConcreteDecorator
    NotificadorBaseDecorator <|-- SlackConcreteDecorator
```

**A conta que justifica o padrão:** com 3 canais opcionais, a herança pede até 2³ = 8 combinações. Com Decorator são 3 classes, e a combinação é feita em tempo de execução.

**O erro que o diagrama não mostrava (E11):** os decorators concretos sobrescreviam o método e não chamavam `base`. Em um teste com os quatro canais empilhados e mensageiros falsos, **só o Slack enviou**. A correção foi delegar primeiro:

```csharp
// projeto, resumido: delega para a camada de dentro e depois soma o próprio envio
public override async Task<string> CriarMensagemAsync(
    string Mensagem, string Assunto, string Destinatario, Fatura faturaParaEnviar)
{
    var anterior = await base.CriarMensagemAsync(Mensagem, Assunto, Destinatario, faturaParaEnviar);

    var enviado = await _messenger.EnviarMensagemAsync(MontarSms(Mensagem, Assunto, faturaParaEnviar));
    return $"{anterior} | {(enviado ? "SMS enviado." : "Falha no SMS.")}";
}
```

Com a chamada a `base`, a mesma pilha envia na ordem e-mail, SMS e Slack: a chamada desce até o miolo e cada camada age na volta.

**Nível avançado**
- **Invariante:** quem chama não percebe a diferença. O decorator respeita o contrato inteiro, inclusive exceções, cancelamento e valor de retorno.
- **A ordem é regra de negócio:** log **por fora** da nova tentativa registra uma vez, e **por dentro** registra cada tentativa. Cache por fora de autorização entrega dado a quem não podia ver. Escreva a ordem no registro e teste.
- **Política de falha:** decida se um canal com erro interrompe os outros. Cobrança interrompe. Notificação costuma registrar e seguir.
- **Interface pequena:** cada método a mais é um método a repassar em cada camada. Com mais de três ou quatro, divida o contrato.
- **Alternativas no .NET:** `DelegatingHandler` para HTTP, *middleware* para requisições e *pipeline behaviors* para comandos. São a mesma ideia com a infraestrutura pronta.
- **Teste que não pode faltar:** duas ou mais camadas empilhadas, conferindo a ordem e a contagem dos efeitos.

**Erros relacionados:** E11, E12, E13.
**Estado:** o `Worker` usa só o `EmailComponent`. Os outros canais estão escritos, mas fora do fluxo.

---

## 7. Facade · Pedidos

**Intenção:** oferecer uma chamada simples para um conjunto de serviços.
**Problema real:** finalizar um pedido passa por estoque, pagamento, envio e notificação, em uma ordem certa e com desfazer em caso de falha.
**Código:** [Facade_Pattern/APIPedidos](../../Facade_Pattern/README.md)

| Papel | Classe |
|---|---|
| Cliente | Endpoint `POST /v1/pedidos` |
| Facade | `IPedidoFacade`, `PedidoFacade` |
| Subsistema | `IEstoqueService`, `IPagamentoService`, `IEnvioService`, `INotificacaoService` |

```mermaid
flowchart TD
    A[POST /v1/pedidos] --> V{Dados válidos?}
    V -->|não| X[Cancelado, 400]
    V -->|sim| E{Reservou estoque?}
    E -->|não| X
    E -->|sim| P{Cobrou?}
    P -->|não| L[Libera estoque] --> X
    P -->|sim| T[Agenda entrega]
    T -->|ok| N[Notifica, 200]
    T -->|exceção| Q[Estorna a cobrança<br/>e libera o estoque]
```

**O que funcionou:** o endpoint conhece uma única interface. A regra de transição de status mora na entidade `Pedido` (`ConfirmarPagamento`, `MarcarComoEnviado`, `Cancelar`), e a fachada só coordena.

**O erro que ensinou mais (E14):** quando o envio falhava depois da cobrança, a fachada liberava o estoque e não estornava. O teste mostrou `reservou > cobrou > liberou estoque`. A correção registra o desfazer junto com o fazer, e o teste passou a mostrar `reservou > cobrou > estornou > liberou`:

```csharp
// projeto, resumido: cada etapa concluída empilha a sua compensação
var desfazer = new Stack<Action>();
try
{
    _estoque.Reservar(sku, 1);
    desfazer.Push(() => _estoque.Liberar(sku, 1));

    _pagamento.Cobrar(cliente, valor);
    desfazer.Push(() => _pagamento.Estornar(cliente, valor));

    _envio.AgendarEntrega(cliente, endereco);
}
catch
{
    while (desfazer.TryPop(out var acao)) acao(); // estorna e depois libera
    throw;
}
```

**Nível avançado**
- **Invariante:** ou a operação termina, ou o mundo volta a um estado aceitável. A fachada responde pelos dois.
- **Limite de tamanho:** ela coordena, e não decide. Regra de preço, status ou elegibilidade vai para a entidade. Passou de seis dependências, divida por caso de uso.
- **Ordem das etapas:** faça primeiro o que é reversível e barato, e deixe por último o que é difícil de desfazer. Reservar vem antes de cobrar, e cobrar antes de despachar.
- **O ponto sem volta:** depois dele, nada de compensar. O que vem a seguir, como a notificação, é repetido ou registrado, mas não desfaz a venda.
- **Assíncrono:** com HTTP real, os contratos devem ser `async` e receber `CancellationToken`. As compensações ignoram o cancelamento.
- **Teste que não pode faltar:** uma falha simulada em **cada** etapa, conferindo a lista exata de efeitos.

**Erros relacionados:** E14, E15.
**Estado:** funciona com serviços simulados em memória.

---

## 8. Observer · Monitor de desempenho

**Intenção:** avisar vários interessados quando algo muda, sem conhecê-los.
**Problema real:** ler CPU, memória e temperatura a cada 5 segundos e registrar cada leitura.
**Código:** [Observer_Pattern/PerformanceWatcher](../../Observer_Pattern/PerformanceWatcher/README.md) · [GIF do fluxo](../../Observer_Pattern/PerformanceWatcher/assets/fluxo.gif)

| Papel | Classe |
|---|---|
| Subject | `ISubject` (`Attach`, `Detach`, `Notify`) |
| Concrete Subjects | `CpuMonitor`, `MemoryMonitor`, `TemperatureMonitor` |
| Observer | `IObserver` (`Update`) |
| Concrete Observer | `FileObserver` |
| Fonte da leitura | `IMetrics<T>`, implementada na Infrastructure |

```mermaid
sequenceDiagram
    participant W as Worker
    participant M as CpuMonitor
    participant L as IMetrics
    participant O as FileObserver
    participant F as Arquivo de log
    participant C as Console
    loop a cada 5 s
        W->>M: CheckCpuUsage()
        M->>L: GetMetrics()
        L-->>M: CpuReading
        M->>M: Notify()
        M->>O: Update(this)
        O->>F: grava uma linha
    end
    C->>F: lê as linhas novas
```

**O que funcionou:** `IMetrics<T>` separa "de onde vem a leitura" de "o que fazer com ela". O Core não conhece o Windows e aceita um leitor falso no teste. Service e Console trocam dados por um arquivo aberto com `FileShare.ReadWrite`.

**O erro que só aparecia com o tempo (E16):** o `Worker` chamava `Attach` dentro do laço, então cada ciclo inscreveria mais um observador. A tabela vem de um teste que simula o laço.

| Ciclo | Observadores | Linhas gravadas no ciclo | Total |
|---|---|---|---|
| 1 | 1 | 1 | 1 |
| 2 | 2 | 2 | 3 |
| 3 | 3 | 3 | 6 |
| 4 | 4 | 4 | 10 |

```csharp
// projeto, resumido: inscreve uma vez, no construtor, e o laço só coleta
var fileObserver = new FileObserver("performance-watcher.log");
foreach (var monitor in monitors)
    monitor.Attach(fileObserver);
```

**Um erro escondia o outro (E22):** o laço lia `.Result` do timer antes de ele terminar, e o serviço parava no primeiro ciclo. Só depois dessa correção o E16 ficaria visível. Corrigiu um erro, teste de novo o caminho inteiro.

**Nível avançado**
- **Invariante:** o sujeito não conhece os observadores, e um observador com problema não derruba os outros nem o sujeito.
- **Vazamento:** observador inscrito e nunca removido mantém o objeto vivo. Quem inscreve é dono da remoção. Devolver um `IDisposable` no `Attach` deixa isso explícito.
- **Alteração durante o aviso:** inscrever ou remover dentro de `Update` quebra o `foreach`. Percorra uma cópia (`_observers.ToArray()`).
- **Empurrar ou puxar:** `Update(subject)` obriga o observador a descobrir o tipo com `is`. Um contrato tipado, como `IObserver<CpuReading>`, elimina essa cadeia (E17).
- **Lentidão:** o aviso síncrono atrasa o laço. Se o observador faz E/S, publique em um `Channel<T>` e consuma em segundo plano.
- **Alternativas no .NET:** `event` dentro do mesmo componente, `IObservable<T>` para fluxos e fila quando cruza processos ou não pode perder mensagem.
- **Teste que não pode faltar:** vários ciclos seguidos, conferindo a contagem, e um observador que lança exceção.

**Erros relacionados:** E16, E17, E22.
**Estado:** CPU e memória funcionam no Windows. A leitura de temperatura ainda é provisória e devolve 0.

---

## 9. Strategy · Fretes

**Intenção:** colocar cada variação de um algoritmo em uma classe, todas com o mesmo contrato.
**Problema real:** calcular o frete de uma transportadora com entrega expressa, normal e retirada no local.
**Código:** [Strategy_Pattern](../../Strategy_Pattern/README.md) · [GIF do fluxo](../../Strategy_Pattern/assets/fluxo.gif)

| Papel | Classe |
|---|---|
| Context | `CalculadoraDeFrete` (`IFreteContext`) |
| Strategy | `IFreteStrategy` |
| Concrete Strategies | `FreteExpresso`, `FreteNormal`, `RetirarNoLocal` |

```mermaid
classDiagram
    class CalculadoraDeFrete {
        -IFreteStrategy _estrategia
        +Usar(novaEstrategia)
        +CalcularFrete(peso, distancia) decimal
    }
    class IFreteStrategy {
        <<interface>>
        +Calcular(peso, distancia) decimal
    }
    CalculadoraDeFrete o--> IFreteStrategy : delega
    IFreteStrategy <|.. FreteExpresso
    IFreteStrategy <|.. FreteNormal
    IFreteStrategy <|.. RetirarNoLocal
```

| Estratégia | Regra atual | 4 kg e 300 km |
|---|---|---|
| `FreteExpresso` | `3 * (peso * 0.5) + (distancia * 0.2)` | 66,00 |
| `FreteNormal` | `(peso * 0.5) + (distancia * 0.2)` | 62,00 |
| `RetirarNoLocal` | sem custo | 0,00 |

**A peça que falta (E19):** só `FreteExpresso` está registrado, então todo pedido é expresso. O padrão mostra o seu valor quando a requisição escolhe:

```csharp
// sugestão: cada estratégia informa o próprio código
public interface IFreteStrategy
{
    string Codigo { get; }
    decimal Calcular(decimal peso, int distancia);
}

// a injeção de dependência entrega todas, e o seletor encontra a certa
public sealed class SeletorDeFrete(IEnumerable<IFreteStrategy> estrategias)
{
    private readonly Dictionary<string, IFreteStrategy> _porCodigo =
        estrategias.ToDictionary(e => e.Codigo, StringComparer.OrdinalIgnoreCase);

    public IFreteStrategy Obter(string codigo) =>
        _porCodigo.TryGetValue(codigo, out var estrategia)
            ? estrategia
            : throw new ArgumentException($"Tipo de frete não suportado: '{codigo}'.");
}
```

Regra nova passa a ser uma classe nova e uma linha de registro. Nenhum `switch` muda.

**Decisões em aberto**
- **Camada:** as três estratégias só fazem conta. Pela regra da seção 3, o lugar delas é o Core (aqui, Domain ou Application). Uma estratégia que consultasse uma transportadora por HTTP ficaria na Infrastructure.
- **Regra do Expresso:** o `3 *` multiplica só o peso. Se a intenção era triplicar o frete, faltam parênteses: 4 kg e 300 km dariam 186, e não 66.

**Nível avançado**
- **Invariante:** qualquer estratégia pode ocupar o lugar de outra sem que o contexto mude. Se o contexto pergunta o tipo, o contrato está incompleto.
- **Sem estado:** estratégia que só calcula é pura e pode ser Singleton. Guardar valor entre chamadas causa mistura entre requisições.
- **Escolha fora do contexto:** quem escolhe é o seletor ou a borda. O contexto não recebe `string tipo`.
- **Versão leve:** para uma fórmula curta e sem dependência, um `Func<decimal, int, decimal>` resolve. Suba para interface quando houver nome, dependência ou teste próprio.
- **Parâmetros divergentes:** se cada regra precisa de dados diferentes, passe um `record` com o contexto do cálculo. Parâmetro ignorado por metade das estratégias indica contrato errado.
- **Arredondamento:** defina em um só lugar quando e como arredondar (`Math.Round(valor, 2, MidpointRounding.AwayFromZero)`, por exemplo). Cada estratégia arredondando de um jeito gera diferença de centavos.
- **Teste que não pode faltar:** a tabela de valores de cada regra e um teste que percorre todas as estratégias registradas, garantindo código único.

**Erros relacionados:** E18, E19, E20, E21.
**Estado:** compila e responde certo para o Expresso, que é a única estratégia registrada.

---

## 10. Engenharia além do padrão

O padrão organiza as classes. O que decide se o sistema aguenta produção está nesta seção. Use como referência ao desenhar (passo 4) e ao revisar.

### 10.1 Falhas em chamadas externas

| Situação | O que você sabe | O que fazer |
|---|---|---|
| Resposta de recusa (`4xx` de negócio) | Não aconteceu | Resultado tipado. Não repita |
| `429` ou `503` | Provavelmente não aconteceu | Repita com espera crescente e variação aleatória, respeitando `Retry-After` |
| Timeout ou conexão perdida | **Nada** (R06) | Consulte pela chave ou repita com a **mesma** chave |
| Sucesso, mas o processo caiu antes de gravar | Aconteceu, e você não registrou | Reconciliação: uma rotina consulta os pendentes |

```csharp
// Infrastructure: cliente tipado com resiliência (pacote Microsoft.Extensions.Http.Resilience)
services.AddHttpClient<IGatewayPagamento, MercadoPagoGateway>(c => c.BaseAddress = new Uri(url))
    .AddStandardResilienceHandler(o => o.Retry.DisableForUnsafeHttpMethods());
```

O tratamento padrão repete **todos** os métodos HTTP, inclusive `POST`. Desligue para métodos inseguros, a menos que o fornecedor aceite chave de idempotência e você a envie. Não crie `HttpClient` com `new` a cada chamada: use `IHttpClientFactory`.

### 10.2 Idempotência e concorrência

- **Chave estável:** derive da operação de negócio (`pedido-{id}`), e nunca de `Guid.NewGuid()` dentro da tentativa. Chave nova a cada tentativa não protege nada.
- **Consultar antes não basta.** Duas requisições podem ler o mesmo estado. A garantia vem de um índice único, de um `UPDATE ... WHERE status = @esperado` ou de um token de concorrência (`rowversion`).
- **Transição de estado mora na entidade**, que recusa o que não é permitido. `Pedido.MarcarComoEnviado()` lança se o pagamento não foi aprovado.
- **Estado compartilhado:** um Singleton atende várias threads. Prefira imutável. Se precisar mudar, use `ConcurrentDictionary`, `Interlocked` ou `SemaphoreSlim` em código `async`, porque `lock` não aceita `await`.

### 10.3 Consistência entre passos

| Você precisa | Use |
|---|---|
| Vários registros no mesmo banco | Uma transação |
| Banco e mensagem para fora | **Outbox:** grave a mensagem na mesma transação e publique depois |
| Vários serviços externos em sequência | **Saga:** cada etapa com compensação, como na seção 11 |
| Receber a mesma mensagem mais de uma vez | **Inbox:** grave o id processado com índice único |

A pilha de compensações em memória resolve a falha de uma etapa. Ela **não** resolve a queda do processo no meio. Se isso importa, grave o estado da saga antes de cada passo.

### 10.4 Webhooks

1. Valide a origem com a assinatura do fornecedor antes de ler o conteúdo. O Mercado Pago envia o cabeçalho `x-signature`.
2. Responda rápido com `200` ou `201`, e processe depois se for demorado. Sem confirmação, o Mercado Pago reenvia.
3. Pegue o id do recurso (`data.id`), e não o da notificação (`id`).
4. Consulte a API para saber o status real (R09).
5. Aceite repetição e ordem trocada. Um aviso antigo não pode voltar um pedido já pago.

### 10.5 Injeção de dependência

| Regra | Motivo |
|---|---|
| Singleton não recebe Scoped | A instância fica presa para sempre (*captive dependency*) |
| `BackgroundService` abre um escopo por ciclo com `IServiceScopeFactory.CreateAsyncScope()` | Ele vive a aplicação inteira |
| `IServiceProvider` só na composição ou dentro de uma fábrica | Fora disso é *service locator*: a dependência fica escondida |
| Ligue `ValidateOnBuild` e `ValidateScopes` nos testes | O erro aparece na montagem, e não na primeira requisição |
| Não chame `Dispose` no que o contêiner entregou | Quem cria é quem descarta |

Várias implementações do mesmo contrato: `IEnumerable<T>` quando todas participam ou o código escolhe por propriedade. *Keyed services* (a partir do .NET 8) quando a chave é conhecida no registro.

### 10.6 Erros, logs e segurança

- **Fronteira única:** traduza exceção para HTTP em um só lugar (`IExceptionHandler` com `ProblemDetails`). Controller não repete `try/catch`.
- **`throw;`**, e nunca `throw ex;`, que apaga a pilha original.
- **Cancelamento não é erro.** Não registre `OperationCanceledException` como falha quando o token foi cancelado.
- **Log estruturado:** `LogInformation("Pedido {PedidoId} pago", id)`. Sem interpolação, para a ferramenta conseguir filtrar.
- **Nunca registre** cartão, token, senha, CPF ou corpo inteiro de requisição.
- **Valor vem do servidor.** Preço, desconto, usuário e permissão nunca são aceitos do front sem conferência.
- **Valide na borda**, com DTO de entrada, e a entidade protege as próprias regras. As duas coisas são necessárias.

### 10.7 Testes que valem a pena

| Teste | Prova | Não use para |
|---|---|---|
| **Unidade** com dublê escrito à mão | Regra e ordem dos efeitos | Conferir detalhe interno da classe |
| **Contrato** do adaptador, com resposta real gravada | O JSON do fornecedor vira o seu `record` | Regra de negócio |
| **Integração** com `WebApplicationFactory` | Rota, serialização, registro e status HTTP | Todas as combinações de regra |
| **Caracterização** | O que o código faz hoje, antes de refatorar | Definir o que é certo |

- Teste **comportamento observável**: resultado, ordem dos efeitos e estado final.
- Injete tempo com `TimeProvider` e aleatoriedade por interface. `DateTime.Now` no meio da regra torna o teste instável.
- Todo defeito corrigido ganha um teste que falhava antes.
- Rode também com a cultura `pt-BR`. É assim que o E02 aparece.

### 10.8 Do código ruim ao padrão, sem quebrar

1. **Fixe** o comportamento atual com testes de caracterização, inclusive o que parece estranho.
2. **Extraia** o trecho que varia para um método, sem mudar a lógica.
3. **Crie o contrato** a partir do que quem chama precisa, e não do que a classe atual oferece.
4. **Mova** uma variação por vez. O código compila e os testes passam a cada passo.
5. **Troque** quem escolhe: do `switch` para o registro ou o seletor.
6. **Apague** o caminho antigo. Dois caminhos vivos são pior do que o código original.
7. **Só então** corrija os comportamentos estranhos, cada um com o seu teste.

| Cheiro | Primeiro passo | Destino provável |
|---|---|---|
| `switch` com fórmula em cada caso | Extrair um método por caso | Strategy |
| `switch` com `new` em cada caso | Juntar em um método `Criar` | Factory Method |
| `bool` que liga comportamento extra | Extrair o extra para outra classe com o mesmo contrato | Decorator |
| Controller com quatro dependências e ordem fixa | Mover a sequência para uma classe | Facade |
| Chamadas `x.Avisar(); y.Avisar();` no fim do método | Criar um contrato único de reação | Observer |
| Construtor com muitos opcionais | `record` com `init` | Builder, só se houver ordem ou validação entre partes |
| `switch` pelo status em vários métodos | Reunir as transições na entidade | State |

### 10.9 Padrões combinados

| Combinação | Como se encaixam | Cuidado |
|---|---|---|
| Factory + Strategy | A fábrica ou o seletor escolhe, e o contexto usa | Não deixe a fábrica executar |
| Adapter + Factory | O adaptador traduz o fornecedor antes da escolha | O código do fornecedor não chega ao `switch` |
| Decorator + Strategy | Log, cache ou nova tentativa em volta de qualquer estratégia | A ordem das camadas muda o resultado |
| Facade + Observer | A fachada fecha a operação, e os observadores reagem | Falha no aviso não desfaz a venda |
| Builder + Factory | A fábrica escolhe o emissor, e o builder monta o documento | Um só ponto de validação, no `Build()` |

---

## 11. Implementação de referência

Um checkout que junta Strategy, Factory, Decorator, Facade e Observer, com compensação e idempotência. **É o padrão de qualidade esperado de você.** O código foi compilado como C# 12 no .NET 10, com avisos tratados como erro, e os 6 testes passam. É uma sugestão deste documento, e não um projeto do repositório.

**O que observar antes de copiar a forma**

| Decisão | Motivo |
|---|---|
| Frete e gateway são resolvidos **antes** da reserva | Tipo inválido falha sem deixar efeito para desfazer |
| A compensação da cobrança entra na pilha **antes** da chamada | Timeout não prova que a cobrança deixou de acontecer (R06) |
| `EstornarAsync` aceita chave sem cobrança | Compensar precisa ser seguro mesmo quando nada aconteceu |
| Compensação usa `CancellationToken.None` | O cliente desistir não pode interromper o estorno |
| Compensação que falha vira log crítico, e as outras continuam | Uma falha não pode impedir a liberação do estoque |
| Observadores rodam fora do `try` principal | Um e-mail com erro não estorna uma venda concluída |
| O decorator é aplicado na fábrica | Todo gateway ganha log, sem que nenhum saiba disso |

**Limite conhecido:** a pilha vive em memória. Se o processo cair entre a cobrança e o envio, é preciso o estado gravado da seção 10.3.

### Core

```csharp
using Microsoft.Extensions.Logging;

namespace Loja.Core;

// ---------- Modelo: dados imutáveis e resultado com nome ----------
public sealed record Pedido(
    Guid Id, string Cliente, string Sku, decimal Subtotal,
    decimal PesoKg, int DistanciaKm, string TipoFrete, string MeioPagamento);

public enum StatusCheckout { Aprovado, SemEstoque, PagamentoRecusado }
public sealed record ResultadoCheckout(StatusCheckout Status, decimal Total = 0, string? Rastreio = null);

// ---------- Strategy: cada regra informa o próprio código ----------
public interface IFreteStrategy
{
    string Codigo { get; }
    decimal Calcular(decimal pesoKg, int distanciaKm);
}

public sealed class FreteNormal : IFreteStrategy
{
    public string Codigo => "normal";
    public decimal Calcular(decimal pesoKg, int distanciaKm) => pesoKg * 0.5m + distanciaKm * 0.2m;
}

public sealed class RetiradaNoLocal : IFreteStrategy
{
    public string Codigo => "retirada";
    public decimal Calcular(decimal pesoKg, int distanciaKm) => 0m;
}

public sealed class SeletorDeFrete(IEnumerable<IFreteStrategy> estrategias)
{
    // ToDictionary falha na inicialização se dois códigos forem iguais
    private readonly Dictionary<string, IFreteStrategy> _porCodigo =
        estrategias.ToDictionary(e => e.Codigo, StringComparer.OrdinalIgnoreCase);

    public IFreteStrategy Obter(string codigo) =>
        _porCodigo.TryGetValue(codigo, out var estrategia)
            ? estrategia
            : throw new ArgumentException($"Tipo de frete não suportado: '{codigo}'.", nameof(codigo));
}

// ---------- Factory: só decide qual gateway usar ----------
public interface IGatewayPagamento
{
    // A mesma chave nunca gera duas cobranças
    Task<bool> CobrarAsync(string chave, decimal valor, CancellationToken ct);

    // Idempotente: sem cobrança para a chave, não faz nada
    Task EstornarAsync(string chave, CancellationToken ct);
}

public interface IGatewayFactory
{
    IGatewayPagamento Criar(string meioPagamento);
}

// ---------- Decorator: soma log sem mudar o gateway ----------
public sealed class GatewayComLog(IGatewayPagamento interno, ILogger<GatewayComLog> log) : IGatewayPagamento
{
    public async Task<bool> CobrarAsync(string chave, decimal valor, CancellationToken ct)
    {
        var aprovado = await interno.CobrarAsync(chave, valor, ct); // delega sempre
        log.LogInformation("Cobrança {Chave}: aprovada = {Aprovado}", chave, aprovado);
        return aprovado;
    }

    public async Task EstornarAsync(string chave, CancellationToken ct)
    {
        await interno.EstornarAsync(chave, ct);
        log.LogWarning("Cobrança {Chave} estornada", chave);
    }
}

// ---------- Observer: quem reage ao pedido aprovado ----------
public interface IPedidoObserver
{
    Task AoAprovarAsync(Pedido pedido, CancellationToken ct);
}

// ---------- Contratos do subsistema ----------
public interface IEstoque
{
    Task<bool> ReservarAsync(string sku, CancellationToken ct);
    Task LiberarAsync(string sku, CancellationToken ct);
}

public interface IEnvio
{
    Task<string> AgendarAsync(Pedido pedido, CancellationToken ct);
}

// ---------- Facade: coordena, compensa e avisa ----------
public sealed class CheckoutFacade(
    IEstoque estoque, IEnvio envio, SeletorDeFrete fretes, IGatewayFactory gateways,
    IEnumerable<IPedidoObserver> observadores, ILogger<CheckoutFacade> log)
{
    public async Task<ResultadoCheckout> FinalizarAsync(Pedido pedido, CancellationToken ct)
    {
        // 1. Valida e calcula antes de qualquer efeito externo
        var total = pedido.Subtotal + fretes.Obter(pedido.TipoFrete).Calcular(pedido.PesoKg, pedido.DistanciaKm);
        var gateway = gateways.Criar(pedido.MeioPagamento);
        var chave = $"pedido-{pedido.Id}";

        if (!await estoque.ReservarAsync(pedido.Sku, ct))
            return new(StatusCheckout.SemEstoque);

        // 2. Cada efeito externo tem a sua compensação
        var compensacoes = new Stack<Func<Task>>();
        compensacoes.Push(() => estoque.LiberarAsync(pedido.Sku, CancellationToken.None));

        string rastreio;
        try
        {
            // Registrada antes: um timeout não prova que a cobrança deixou de acontecer
            compensacoes.Push(() => gateway.EstornarAsync(chave, CancellationToken.None));
            if (!await gateway.CobrarAsync(chave, total, ct))
            {
                await CompensarAsync(compensacoes);
                return new(StatusCheckout.PagamentoRecusado);
            }

            rastreio = await envio.AgendarAsync(pedido, ct);
        }
        catch
        {
            await CompensarAsync(compensacoes);
            throw;
        }

        // 3. O pedido está fechado: uma falha de aviso não desfaz a venda
        foreach (var observador in observadores)
        {
            try { await observador.AoAprovarAsync(pedido, CancellationToken.None); }
            catch (Exception e) { log.LogError(e, "Falha ao avisar {Observador}", observador.GetType().Name); }
        }

        return new(StatusCheckout.Aprovado, total, rastreio);
    }

    private async Task CompensarAsync(Stack<Func<Task>> compensacoes)
    {
        while (compensacoes.TryPop(out var desfazer))
        {
            try { await desfazer(); }
            catch (Exception e) { log.LogCritical(e, "Compensação falhou: exige correção manual"); }
        }
    }
}
```

### Infrastructure: a escolha do gateway e o registro

```csharp
using Loja.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Loja.Infrastructure;

public sealed class GatewayFactory(IServiceProvider provedor, ILogger<GatewayComLog> log) : IGatewayFactory
{
    public IGatewayPagamento Criar(string meioPagamento)
    {
        var gateway = provedor.GetKeyedService<IGatewayPagamento>(meioPagamento)
            ?? throw new ArgumentException($"Meio de pagamento não suportado: '{meioPagamento}'.", nameof(meioPagamento));
        return new GatewayComLog(gateway, log);
    }
}

public static class DependencyInjection
{
    public static IServiceCollection AddCheckout(this IServiceCollection services)
    {
        services.AddSingleton<IFreteStrategy, FreteNormal>();
        services.AddSingleton<IFreteStrategy, RetiradaNoLocal>();
        services.AddSingleton<SeletorDeFrete>();
        services.AddScoped<IGatewayFactory, GatewayFactory>();
        services.AddScoped<CheckoutFacade>();
        return services;
    }
}
```

### Testes

```csharp
using Loja.Core;
using Loja.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Loja.Testes;

public class CheckoutFacadeTestes
{
    private readonly List<string> _passos = [];

    [Fact]
    public async Task Aprovado_cobra_subtotal_mais_frete()
    {
        var resultado = await Finalizar(new Cenario());

        Assert.Equal(new ResultadoCheckout(StatusCheckout.Aprovado, 162m, "BR1"), resultado);
        Assert.Equal(["reservou", "cobrou 162", "agendou", "avisou"], _passos);
    }

    [Fact]
    public async Task Envio_com_falha_estorna_e_depois_libera()
    {
        await Assert.ThrowsAsync<HttpRequestException>(() => Finalizar(new Cenario { EnvioFalha = true }));

        Assert.Equal(["reservou", "cobrou 162", "estornou", "liberou"], _passos);
    }

    [Fact]
    public async Task Timeout_na_cobranca_tambem_estorna()
    {
        await Assert.ThrowsAsync<TimeoutException>(() => Finalizar(new Cenario { CobrancaExpira = true }));

        Assert.Equal(["reservou", "estornou", "liberou"], _passos);
    }

    [Fact]
    public async Task Observador_com_erro_nao_desfaz_a_venda()
    {
        var resultado = await Finalizar(new Cenario { AvisoFalha = true });

        Assert.Equal(StatusCheckout.Aprovado, resultado.Status);
        Assert.DoesNotContain("estornou", _passos);
    }

    [Theory]
    [InlineData("drone", "pix")]
    [InlineData("normal", "cheque")]
    public async Task Tipo_desconhecido_falha_antes_de_qualquer_efeito(string frete, string meio)
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Finalizar(new Cenario(), frete, meio));

        Assert.Empty(_passos);
    }

    private async Task<ResultadoCheckout> Finalizar(Cenario cenario, string frete = "normal", string meio = "pix")
    {
        var duble = new Duble(cenario, _passos);
        var services = new ServiceCollection().AddLogging().AddCheckout();
        services.AddSingleton<IEstoque>(duble);
        services.AddSingleton<IEnvio>(duble);
        services.AddSingleton<IPedidoObserver>(duble);
        services.AddKeyedSingleton<IGatewayPagamento>("pix", duble);

        // Pega dependência ausente e Scoped preso em Singleton já na montagem
        await using var provedor = services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });
        await using var escopo = provedor.CreateAsyncScope();

        var pedido = new Pedido(Guid.NewGuid(), "Ana", "SKU-1", 100m, 4m, 300, frete, meio);
        return await escopo.ServiceProvider.GetRequiredService<CheckoutFacade>()
            .FinalizarAsync(pedido, CancellationToken.None);
    }

    private sealed record Cenario
    {
        public bool EnvioFalha { get; init; }
        public bool CobrancaExpira { get; init; }
        public bool AvisoFalha { get; init; }
    }

    private sealed class Duble(Cenario cenario, List<string> passos)
        : IEstoque, IEnvio, IGatewayPagamento, IPedidoObserver
    {
        public Task<bool> ReservarAsync(string sku, CancellationToken ct) { passos.Add("reservou"); return Task.FromResult(true); }
        public Task LiberarAsync(string sku, CancellationToken ct) { passos.Add("liberou"); return Task.CompletedTask; }

        public Task<bool> CobrarAsync(string chave, decimal valor, CancellationToken ct)
        {
            if (cenario.CobrancaExpira) throw new TimeoutException();
            passos.Add($"cobrou {valor:0}");
            return Task.FromResult(true);
        }

        public Task EstornarAsync(string chave, CancellationToken ct) { passos.Add("estornou"); return Task.CompletedTask; }

        public Task<string> AgendarAsync(Pedido pedido, CancellationToken ct)
        {
            if (cenario.EnvioFalha) throw new HttpRequestException("transportadora fora do ar");
            passos.Add("agendou");
            return Task.FromResult("BR1");
        }

        public Task AoAprovarAsync(Pedido pedido, CancellationToken ct)
        {
            if (cenario.AvisoFalha) throw new InvalidOperationException();
            passos.Add("avisou");
            return Task.CompletedTask;
        }
    }
}
```

---

## 12. Confusões com conceitos

Dúvidas que surgiram de verdade durante o estudo, com um teste rápido para cada uma.

### Factory Method ou Strategy?

**A dúvida:** os dois têm uma interface e várias classes, cada uma com a sua regra.

| | Factory Method | Strategy |
|---|---|---|
| Pergunta | Qual objeto eu crio? | De que jeito eu calculo? |
| Você recebe | Um objeto | O resultado do cálculo |
| Quando termina | Assim que o objeto existe | Depois de executar o algoritmo |

**Teste:** apague mentalmente o `new`. Se não sobra nada, era Factory. Se sobra um algoritmo que você poderia trocar por outro, é Strategy. Os dois trabalham bem juntos: a fábrica cria a estratégia, e o contexto a usa.

### Herança ou agregação?

**A dúvida:** quem vem da herança estranha o objeto que guarda outro da mesma interface.

- Herança: **é um**, definido na compilação.
- Agregação: **tem um**, montado em tempo de execução.

**Teste:** as variações são "A **ou** B"? Herança serve. São "A **e/ou** B **e/ou** C"? Use Decorator. O decorator usa as duas: herança para ter o mesmo tipo, agregação para somar comportamento.

### Api ou Infrastructure?

**A dúvida:** `IntegracaoService` chama a API do Mercado Pago, então não deveria ficar na camada de Api?

A palavra tem dois sentidos. A **sua** API é a entrada. A API **dos outros** é um serviço externo.

**Teste:** quem começou a conversa? Se foi o outro lado, é Api (`WebHookPagamentos`). Se foi você, é Infrastructure (`IntegracaoService`). O mesmo fornecedor pode aparecer nos dois lados.

### Singleton ou Scoped?

**A dúvida:** o comentário no `Program.cs` do Facade diz que os serviços precisam ser Singleton porque a fachada é Scoped.

A regra é o contrário do que parece. Um Scoped pode receber Singleton, Scoped ou Transient. O problema é um **Singleton receber um Scoped**: ele segura a instância da primeira requisição para sempre (*captive dependency*).

**Teste:** o serviço guarda algo que pertence a uma requisição, como um `DbContext`? Scoped. Não guarda estado ou é seguro entre threads? Pode ser Singleton. O padrão Facade não exige nenhum dos dois.

### Decorator, Proxy ou Facade?

| Padrão | Interface | Intenção |
|---|---|---|
| Decorator | A mesma do objeto | Somar comportamento |
| Proxy | A mesma do objeto | Controlar o acesso (cache, permissão) |
| Facade | Uma nova, mais simples | Esconder vários serviços |

### Strategy ou State?

A forma é igual. Na Strategy, quem escolhe é o cliente, e as estratégias não se conhecem. No State, o próprio objeto muda de estado, e cada estado sabe para onde pode ir.

### Builder ou Factory?

A fábrica decide **qual** objeto e entrega de uma vez. O builder decide **como** montar e entrega no fim das etapas. Em emissão de nota, a fábrica escolheria o emissor, e o builder montaria o documento.

---

## 13. Catálogo de erros

**Situação** vale para 28/12/2026. "Verificado" quer dizer que o comportamento foi reproduzido em uma cópia do código.

| Código | Projeto | Sintoma | Causa | Correção | Situação |
|---|---|---|---|---|---|
| **E01** | Builder | Não dá para trocar o builder nem testar o Director isolado | `NFSeBuilder` é estático. O README cita `iNFSeBuilder`, que não existe no código | Criar a interface e injetar no Director | Aberto |
| **E02** | Builder | `ValorLiquidoNfse=1234,5` com vírgula, enquanto os outros valores usam ponto | `decimal` interpolado sem cultura. Verificado com `pt-BR` | `ToString("F2", CultureInfo.InvariantCulture)` | Aberto |
| **E03** | Builder | `Versao=v1.01    INCLUIRDPS` na mesma linha | Raw string não termina com quebra de linha. Verificado | Unir os blocos com `Environment.NewLine` | Aberto |
| **E04** | Builder | Criar uma nota faz chamada HTTP e trava a thread | `Localidade` consulta o ViaCEP no construtor com `GetAwaiter().GetResult()`, e `NFSeNacional` passa um CEP fixo | Buscar o endereço antes, em um serviço assíncrono, e passar pronto | Aberto |
| **E05** | Factory | A fábrica devolvia `int` e fazia todo o processamento | Criação e uso no mesmo método | Fábrica devolve `iProduct`; `PagamentoService` processa | Corrigido |
| **E06** | Factory | Códigos 202, 500 e 505 com significado inventado | Resultado de negócio representado como número HTTP. 505 é "versão HTTP não suportada" | Enum no Core, tradução para HTTP na Api | Corrigido |
| **E07** | Factory | Criar um pagamento sempre falhava | Propriedades com `NotImplementedException` e entrada do tipo `object` | Propriedades reais e DTO tipado | Corrigido |
| **E08** | Factory | `RuntimeBinderException: 'object' does not contain a definition for 'Status'` | Tipo anônimo é `internal`, e o `dynamic` de outro assembly não o enxerga. Verificado | Devolver um `record` público declarado no Core | Corrigido |
| **E09** | Factory | Qualquer notificação marca o pedido como `Pago` | O webhook não consulta o status e lê `id`, que identifica a notificação. O id do pagamento está em `data.id` | Ler `data.id`, consultar o pagamento e só marcar com `approved` | Corrigido |
| **E10** | Factory | Pix real cairia em "tipo não suportado" | A fábrica espera `"pix"`, mas no Mercado Pago o Pix tem `payment_type_id` igual a `bank_transfer`, com `payment_method_id` igual a `pix` | Traduzir os dados do fornecedor antes da fábrica (um Adapter) | Aberto |
| **E11** | Decorator | Pilha com 4 canais envia só o mais externo | Os decorators concretos não chamam `base`. Verificado | Delegar e depois somar o próprio envio | Corrigido |
| **E12** | Decorator | `NU1605` ao restaurar o Service | O Service pede `Microsoft.Bcl.Cryptography` 10.0.16, e a Infrastructure pede 11.0.0-rc.3. Verificado | Usar a mesma versão estável nos dois projetos | Corrigido |
| **E13** | Decorator | `pendenteEnvioDocumento` é verdadeiro quando o documento **foi** enviado | A propriedade devolve `DocumentoFaturaEnviado` sem negar | Inverter o retorno ou o nome | Aberto |
| **E14** | Facade | Cliente cobrado e pedido não enviado | O `catch` libera o estoque e não estorna. Verificado | Uma compensação para cada etapa concluída | Corrigido |
| **E15** | Facade | Comentário afirma que o padrão exige Singleton | Confusão sobre tempo de vida (seção 12) | Corrigir o comentário e escolher pelo estado do serviço | Aberto |
| **E16** | Observer | O log cresce com linhas repetidas e a memória sobe | `Attach` dentro do laço. Verificado com o laço simulado: 1, 3, 6 e 10 linhas em 4 ciclos | Inscrever uma vez, fora do laço | Corrigido |
| **E17** | Observer | Monitor novo obriga a editar o `Worker` | `List<dynamic>` e cadeia de `if (monitor is ...)` | Método comum `Coletar()` na interface | Aberto |
| **E18** | Strategy | `CS0736`: a classe não implementa o membro da interface | `Calcular` está `static`. Método estático é da classe, e a interface pede um método do objeto. Verificado | Remover o `static` | Corrigido |
| **E19** | Strategy | Todo pedido usa Expresso | Só uma estratégia registrada e nenhum critério de escolha | Código por estratégia e seletor (seção 9) | Aberto |
| **E20** | Strategy | JSON chegava com peso 0 e distância 0, sem erro | Propriedades do DTO sem `public` | Tornar públicas | Corrigido |
| **E21** | Strategy | O valor calculado se perdia, ou o cálculo quebrava com nulo | `Calcular` devolvia `void`, e `_estrategia` começava nula | Devolver `decimal` e receber a estratégia no construtor | Corrigido |
| **E22** | Observer | O serviço parava com exceção após o primeiro ciclo, o que escondia o E16 | `.Result` em um `ValueTask` do `PeriodicTimer` ainda não concluído | `await timer.WaitForNextTickAsync(token)` | Corrigido |

### Padrões por trás dos erros

1. **Fazer mais do que o nome diz** (E04, E05): se o método se chama `Criar`, ele cria.
2. **Estrutura certa, comportamento errado** (E11, E16): o diagrama confere, e o teste revela.
3. **Falha silenciosa** (E13, E19, E20): nada quebra, só o resultado está errado. Cubra com teste.
4. **Confiar no formato do outro** (E02, E09, E10): cultura, ids e nomes de campo vêm da documentação, não do palpite.
5. **Esquecer o caminho de volta** (E14): toda etapa que muda algo fora precisa de um desfazer.

---

## 14. Boas práticas e checklist de revisão

**Geral**
- [ ] O nome da classe diz o papel dela no padrão ou no negócio.
- [ ] Core sem referência a SDK, HTTP, banco ou sistema operacional.
- [ ] Dependências entram pelo construtor, por interface.
- [ ] `decimal` para dinheiro. `InvariantCulture` em texto lido por outro sistema.
- [ ] `await` até o fim. Sem `.Result` nem `GetAwaiter().GetResult()`.
- [ ] Segredos em variável de ambiente ou cofre, nunca no código.
- [ ] Erro de negócio vira resultado (enum ou record). Exceção fica para o inesperado.

**Por padrão**
- [ ] **Builder:** existe um `Build()` que valida o que é obrigatório?
- [ ] **Factory:** ela só cria? Tipo desconhecido falha com mensagem clara?
- [ ] **Decorator:** cada camada chama `base`? Existe teste com duas ou mais camadas?
- [ ] **Facade:** só coordena? Cada etapa tem compensação? Tem até 5 ou 6 dependências?
- [ ] **Observer:** inscrição fora do laço? Existe `Detach`? Um observador com erro derruba os outros?
- [ ] **Strategy:** quem escolhe a estratégia? O contexto funciona sem saber qual recebeu?

**Testes que teriam evitado os erros**

| Teste | Evita |
|---|---|
| Empilhar 3 canais falsos e conferir a ordem dos envios | E11 |
| Rodar 4 ciclos e contar as linhas do log | E16 |
| Fazer o envio lançar exceção e conferir o estorno | E14 |
| Gerar a DPS com a cultura `pt-BR` | E02, E03 |
| Notificar com status `rejected` e conferir que o pedido não vira `Pago` | E09 |
| Pedir frete normal e expresso na mesma API | E19 |

---

## 15. Prompts prontos

Cole este arquivo e depois um destes pedidos. Troque o que está entre colchetes.

**Implementar com qualidade de produção**

```text
Modo Implementar. Objetivo: [o que o usuário passa a conseguir fazer].
Contexto: [arquivos ou trecho]. Restrições: [versão do .NET, bibliotecas, prazo].
Siga o ciclo da seção 1.2. Antes do código, mostre os contratos e a tabela de falhas
de cada chamada externa. Entregue código completo, registro de dependências e testes.
Termine dizendo o que você assumiu e o que não foi verificado.
```

**Refatorar sem mudar comportamento**

```text
Modo Refatorar. Código: [cole]. Siga a seção 10.8: comece pelos testes de caracterização
e avance em passos que compilam. Não corrija bugs no caminho: liste-os no fim.
```

**Depurar**

```text
Modo Depurar. Sintoma: [erro ou comportamento]. Esperado: [o quê]. Código e log: [cole].
Dê a causa raiz com evidência, a menor correção e o teste que falhava antes.
Se faltar informação, diga exatamente qual log ou valor eu devo coletar.
```

**Projetar uma integração**

```text
Modo Projetar. Preciso integrar com [fornecedor], documentação: [link ou trecho].
Desenhe contratos no Core, adaptador na Infrastructure, tratamento de timeout, repetição
e webhook, e o que fica gravado para reconciliar. Não invente campos da API.
```

**Revisar, aprender e comparar**

```text
Modo Revisar. Código: [cole]. Use a gravidade e o formato da seção 1.6 e cite regras (R)
e erros (E) quando couber. Mostre a menor correção para cada item, sem reescrever tudo.
```

```text
Tenho este cenário: [descreva]. Pergunte o que varia e quem decide antes de sugerir
um padrão. Depois recomende um, diga qual descartou e quando eu não deveria usar.
```

```text
Quero aprender [padrão] com um caso brasileiro de integração com documentação aberta.
Aja como mentor: me dê o problema, faça uma pergunta por vez e dê pistas antes da resposta.
```

```text
Compare [padrão A] e [padrão B] usando os projetos do documento. Termine com um teste
de uma frase que eu possa usar para decidir.
```

---

## 16. Próximos padrões

Ordem sugerida para continuar, com um cenário para cada um.

| Fase | Padrão | Cenário | Cuidado principal |
|---|---|---|---|
| Dia a dia | Template Method | Importar extratos OFX, CSV e CNAB | Herança amarra. Se tudo varia, use Strategy |
| Dia a dia | Chain of Responsibility | Antifraude de pagamento | A ordem dos elos importa |
| Fluxos | Command | Conta com estorno | Chamada externa nem sempre tem volta |
| Fluxos | State | Ciclo de vida do pedido | Com 2 ou 3 estados, um `switch` é mais legível |
| Fluxos | Adapter | CEP unificado (ViaCEP e BrasilAPI) | Ele traduz. Regra de negócio fica fora |
| Fluxos | Proxy | Cache de cotação de moedas | Controla o acesso, não soma comportamento |
| Estrutura | Composite | Kits e combos de produtos | Um kit não pode conter ele mesmo |
| Estrutura | Singleton | Token OAuth compartilhado | Prefira `AddSingleton` ao `static` |
| Estrutura | Abstract Factory | Família de integração por banco | Produto novo mexe em todas as fábricas |
| Estrutura | Mediator | Central de atendimento | A central pode virar um *God Object* |
| Aprofundar | Iterator | Paginação de API | Enumerar duas vezes refaz as chamadas |
| Aprofundar | Memento | Rascunho de NFSe com desfazer | Limite o histórico |
| Aprofundar | Bridge | Relatórios × formatos | São duas hierarquias, não uma |
| Aprofundar | Prototype | Pedidos recorrentes | `with` faz cópia rasa |
| Raros | Visitor | Impostos da nota | Tipo novo mexe em todos os visitors |
| Raros | Flyweight | Catálogo com NCM compartilhado | O objeto compartilhado é imutável |
| Raros | Interpreter | Regras de cupom | A gramática cresce rápido |

**Ganchos com o que já existe:** State resolve o ciclo do `Pedido` do Facade. Adapter resolve o E10. Chain of Responsibility serve para as validações que ainda são comentários em `EfetuarValidacoes`.

---

## 17. Referências

- [Refactoring Guru: Design Patterns](https://refactoring.guru/design-patterns)
- *Design Patterns: Elements of Reusable Object-Oriented Software* (Gamma, Helm, Johnson e Vlissides)
- [Arquivo de integração TX2: NFSe Padrão Nacional (TecnoSpeed)](https://atendimento.tecnospeed.com.br/hc/pt-br/articles/12263343956375-Arquivo-de-integra%C3%A7%C3%A3o-TX2-NFSe-Padr%C3%A3o-Nacional)
- [Notificações de pagamento (Mercado Pago)](https://www.mercadopago.com.br/developers/pt/docs/checkout-pro-preferences/payment-notifications.md)
- [Obter pagamento (Mercado Pago)](https://www.mercadopago.com.mx/developers/pt/reference/online-payments/checkout-api-payments/get-payment/get)
- [Diretrizes de injeção de dependência (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/extensions/dependency-injection-guidelines)
- [Webhooks (Mercado Pago)](https://www.mercadopago.com.mx/developers/pt/docs/your-integrations/notifications/webhooks)
- [Aplicações HTTP resilientes (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/resilience/http-resilience)
- [Worker Services no .NET (Microsoft Learn)](https://learn.microsoft.com/dotnet/core/extensions/workers)

---

As decisões e a implementação dos projetos são do autor do repositório. A IA apoiou a documentação e a revisão, como descrito em [Uso de IA no projeto](../uso-de-ia.md).
