using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Data.Interfaces;
using FabricaDePagamentos.Core.Factory.Interfaces;

namespace FabricaDePagamentos.Core.Factory;

// Só escolhe e cria o produto. O que acontece com o pagamento depois fica no PagamentoService.
public class PagamentoFactory : iFactory
{
    public iProduct CriarPagamento(DadosPagamento dados) => dados.payment_type_id switch
    {
        "pix" => new PagamentoPix(dados),
        "credit_card" => new PagamentoCartao(dados),
        _ => throw new ArgumentException($"Tipo de pagamento não suportado: '{dados.payment_type_id}'.")
    };
}
