namespace FabricaDePagamentos.Core.Data;

// Dados do pagamento consultado na plataforma
public record PagamentoConsultado(
    long Id,
    string? Status,
    string? DetalheStatus,
    string? TipoPagamento,
    string? MeioPagamento,
    int Parcelas,
    decimal ValorTotalPago);
