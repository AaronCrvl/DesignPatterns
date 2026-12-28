using FabricaDePagamentos.Core.Data.Interfaces;

namespace FabricaDePagamentos.Core.Data;

public class PagamentoPix : iProduct
{
    public string orderId { get; set; }
    public string payment_type_id
    {
        get => "pix";
        set
        {
            if (value != "pix") throw new Exception("");
        }
    }
    public string payment_method_id { get; set; }
    public iPayer payer { get; set; }

    public PagamentoPix(DadosPagamento dados)
    {
        orderId = dados.orderId;
        payment_method_id = dados.payment_method_id;
        payer = new Pagador(dados.payer);
    }

    void EfetuarValidacoes()
    {
        // Validações específicas sobre pix....
        // Possíveis descontos para o modelo de pagamento
        // Validação de formato de pagamento cadastrado
        // Validações de possíveis inadimplências do cliente
    }

    void iProduct.ObjectChecks()
    {
        EfetuarValidacoes();
    }    
}