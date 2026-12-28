using FabricaDePagamentos.Core.Data.Interfaces;

namespace FabricaDePagamentos.Core.Services.Interfaces;

public interface IPagamentoService
{
    Task<EResultadoPagamento> ProcessarPagamentoAsync(iProduct pagamento);
    EResultadoPagamento ProcessarNotificacao(long idPagamento);
}

public enum EResultadoPagamento
{
    Processado,
    PedidoJaPago,
    PedidoCancelado,
    PedidoNaoEncontrado
}
