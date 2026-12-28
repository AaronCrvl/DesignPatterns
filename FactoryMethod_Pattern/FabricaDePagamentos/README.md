# Factory Method Pattern - Criando pagamentos

## Referências:
- [Realizar compras de teste - Checkout Pro (Mercado Pago)](https://www.mercadopago.com.br/developers/pt/docs/checkout-pro-preferences/integration-test/test-purchases)
- [Configurar notificações de pagamento - Webhooks (Mercado Pago)](https://www.mercadopago.com.mx/developers/en/docs/checkout-pro-preferences/payment-notifications.md)
- [GET /v1/payments/{id} - Obter pagamento (Mercado Pago)](https://www.mercadopago.com.mx/developers/pt/reference/online-payments/checkout-api-payments/get-payment/get)
- [GET /v1/payment_methods - Obter meios de pagamento (Mercado Pago)](https://www.mercadopago.com.mx/developers/pt/reference/online-payments/checkout-api-payments/payment-methods/get)
- [Checkout Transparente - Cartões, Orders API (Mercado Pago)](https://www.mercadopago.com.mx/developers/pt/docs/checkout-api-orders/payment-integration/websites/cards)


## Diagrama de Classes do Factory Method
<img width="1307" height="610" alt="image" src="https://github.com/user-attachments/assets/8f79407a-9c79-442d-9374-9e8cbc10361b" />


## Objetivo

O Factory Method Pattern é um modelo criacional que define uma interface geral, mas permite que as subclasses decidam qual implementação fazer.

Este padrão pode ser exemplificado como uma fábrica que pode receber diversos pedidos com características diferentes e é capaz de tratá-los de maneira adequada internamente.

Neste projeto, eu uso o Factory Method para criar o tipo de pagamento adequado sem deixar essa escolha espalhada pelos pontos de entrada da aplicação.

O cenário trabalha com pagamentos via Pix e cartão de crédito, representados por [PagamentoPix](src/FabricaDePagamentos.Core/Data/PagamentoPix.cs) e [PagamentoCartao](src/FabricaDePagamentos.Core/Data/PagamentoCartao.cs).

## Como funciona

A interface [iProduct](src/FabricaDePagamentos.Core/Data/Interfaces/iProduto.cs) define o contrato comum dos pagamentos. A [PagamentoFactory](src/FabricaDePagamentos.Core/Factory/PagamentoFactory.cs) recebe os dados, escolhe a implementação pelo `payment_type_id` e devolve o produto criado:

```csharp
public iProduct CriarPagamento(DadosPagamento dados) => dados.payment_type_id switch
{
    "pix" => new PagamentoPix(dados),
    "credit_card" => new PagamentoCartao(dados),
    _ => throw new ArgumentException($"Tipo de pagamento não suportado: '{dados.payment_type_id}'.")
};
```

A fábrica só cria. Quem usa o pagamento criado é o [PagamentoService](src/FabricaDePagamentos.Core/Services/PagamentoService.cs), que valida, atualiza o pedido e consulta a integração.

O fluxo de entrada de pagamentos está no [ApiPagamentos](src/FabricaDePagamentos.Api/Controllers/ApiPagamentos.cs), que chama a fábrica e depois o serviço. O [WebHookPagamentos](src/FabricaDePagamentos.Api/Controllers/WebHookPagamentos.cs) não cria pagamento, então chama direto o serviço para atualizar o status do pedido no cenário simulado.

Os papéis do padrão neste exemplo são:
- **Factory/ Creator:** [iFactory](src/FabricaDePagamentos.Core/Factory/Interfaces/iFactory.cs), que define a operação de criação.
- **Concrete Factory/ Concrete Creator:** [PagamentoFactory](src/FabricaDePagamentos.Core/Factory/PagamentoFactory.cs), que escolhe e cria o tipo de pagamento.
- **Product:** [iProduct](src/FabricaDePagamentos.Core/Data/Interfaces/iProduto.cs), contrato comum dos produtos.
- **Concrete Products:** [PagamentoPix](src/FabricaDePagamentos.Core/Data/PagamentoPix.cs) e [PagamentoCartao](src/FabricaDePagamentos.Core/Data/PagamentoCartao.cs).

## Estado atual

Eu uso o Mercado Pago como referência para o cenário. A [IntegracaoService](src/FabricaDePagamentos.Infrastructure/Services/IntegracaoService.cs) contém um exemplo de consulta de pagamento, e o `PagamentoService` ilustra o acompanhamento de status e o tratamento de notificações.

Este projeto é um estudo de padrão, não uma integração pronta para uso. O acesso ao banco está simulado no `BDExemplo`, dentro da Infrastructure, e ainda faltam etapas para conectar e executar o fluxo completo, incluindo a configuração da aplicação e a integração real com a plataforma.
