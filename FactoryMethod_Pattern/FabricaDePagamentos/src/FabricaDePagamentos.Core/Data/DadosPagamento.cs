namespace FabricaDePagamentos.Core.Data;

// Dados recebidos no corpo da requisição. A fábrica usa payment_type_id para escolher o produto.
public class DadosPagamento
{
    public string orderId { get; set; } = "";
    public string payment_type_id { get; set; } = "";
    public string payment_method_id { get; set; } = "";
    public DadosPagador payer { get; set; } = new();

    // Usados apenas no cartão de crédito
    public string? token { get; set; }
    public int installments { get; set; } = 1;
}

public class DadosPagador
{
    public string email { get; set; } = "";
    public Identificacao? identification { get; set; }
}
