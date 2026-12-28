using FabricaDePagamentos.Core.Data.Interfaces;

namespace FabricaDePagamentos.Core.Data;

public class PagamentoCartao : iProduct
{
    public string orderId { get; set; }
    public string payment_type_id
    {
        get => "credit_card";
        set
        {
            if (value != "credit_card") throw new Exception("");
        }
    }
    public string payment_method_id { get; set; }
    public iPayer payer { get; set; }
    public string token { get; set; }
    public int installments { get; set; }

    public PagamentoCartao(DadosPagamento dados)
    {
        if (string.IsNullOrWhiteSpace(dados.token))
            throw new ArgumentException("O token do cartão é obrigatório.");

        orderId = dados.orderId;
        payment_method_id = dados.payment_method_id;
        payer = new Pagador(dados.payer);
        token = dados.token;
        installments = dados.installments;
    }

    void EfetuarValidacoes()
    {
        // Validações específicas sobre cartão de crédito....
        // Taxas de juros conforme parcelamento
        // Validação de formato de pagamento cadastrado
        // Validações de possíveis inadimplências do cliente
    }

    void iProduct.ObjectChecks()
    {
        EfetuarValidacoes();
    }
}