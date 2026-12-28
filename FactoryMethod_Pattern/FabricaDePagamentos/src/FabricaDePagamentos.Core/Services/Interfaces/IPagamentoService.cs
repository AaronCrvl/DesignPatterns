using FabricaDePagamentos.Core.Data.Interfaces;

namespace FabricaDePagamentos.Core.Services.Interfaces;

public interface IPagamentoService
{
    Task<EResultadoPagamento> ProcessarPagamentoAsync(iProduct pagamento);
    Task<EResultadoPagamento> ProcessarNotificacaoAsync(long idPagamento);
}

public enum EResultadoPagamento
{
    Processado,
    PedidoJaPago,
    PedidoCancelado,
    PedidoNaoEncontrado,
    PagamentoNaoAprovado
}
