using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Data.Interfaces;
using FabricaDePagamentos.Core.Repositorios.Interfaces;
using FabricaDePagamentos.Core.Services.Interfaces;

namespace FabricaDePagamentos.Core.Services;

// Processa um pagamento que a fábrica já criou: valida, atualiza o pedido e consulta a integração
public class PagamentoService : IPagamentoService
{
    private readonly IPedidoRepositorio _pedidos;
    private readonly IIntegracaoService _integracao;

    public PagamentoService(IPedidoRepositorio pedidos, IIntegracaoService integracao)
    {
        _pedidos = pedidos;
        _integracao = integracao;
    }

    // chamada via API -> enviar o produto para a integração de gerenciamento de pagamento
    public async Task<EResultadoPagamento> ProcessarPagamentoAsync(iProduct pagamento)
    {
        var pedido = _pedidos.Pedidos.FirstOrDefault(pedido => pedido.ID_PEDIDO == pagamento.orderId);
        if (pedido == null || !pedido.ID_PEDIDO.Contains("PED"))
            return EResultadoPagamento.PedidoNaoEncontrado;

        var encerrado = VerificarPedidoEncerrado(pedido);
        if (encerrado.HasValue)
            return encerrado.Value;

        if (pedido.ID_STATUS_PEDIDO == EStatusPedido.EnviadoParaGerenciamento)
        {
            var consulta = await _integracao.BuscarPagamento(pedido.NR_PEDIDO)
                ?? throw new InvalidOperationException($"Pagamento {pedido.NR_PEDIDO} não encontrado.");
            if (consulta.Status == "approved")
            {
                pedido.ID_STATUS_PEDIDO = EStatusPedido.Pago;
                pedido.SalvarPedido();
                return EResultadoPagamento.Processado;
            }

            // ainda em análise ou aguardando pagamento (ex.: Pix): não envia outro
            if (consulta.Status == "pending" || consulta.Status == "in_process" || consulta.Status == "authorized")
                return EResultadoPagamento.Processado;
        }

        pagamento.ObjectChecks();

        // lógica de chamada de API externa....
        // o produto concreto, no caso o pagamento, será gerenciado externamente pelo MercadoPago
        // posteriormente o webhook será notificado pelo MercadoPago sobre as alterações no status do pedido

        pedido.ID_STATUS_PEDIDO = EStatusPedido.EnviadoParaGerenciamento;
        pedido.SalvarPedido();
        return EResultadoPagamento.Processado;
    }

    // chamada via WebHook -> consultar o pagamento e só então atualizar o pedido
    public async Task<EResultadoPagamento> ProcessarNotificacaoAsync(long idPagamento)
    {
        var pedido = _pedidos.Pedidos.FirstOrDefault(pedido => pedido.NR_PEDIDO == idPagamento);
        if (pedido == null)
            return EResultadoPagamento.PedidoNaoEncontrado;

        var encerrado = VerificarPedidoEncerrado(pedido);
        if (encerrado.HasValue)
            return encerrado.Value;

        // a notificação só avisa que algo mudou: quem diz o status é a plataforma
        var consulta = await _integracao.BuscarPagamento(idPagamento)
            ?? throw new InvalidOperationException($"Pagamento {idPagamento} não encontrado.");
        if (consulta.Status != "approved")
            return EResultadoPagamento.PagamentoNaoAprovado;

        pedido.ID_STATUS_PEDIDO = EStatusPedido.Pago;
        pedido.SalvarPedido();
        return EResultadoPagamento.Processado;
    }

    private static EResultadoPagamento? VerificarPedidoEncerrado(Pedido pedido) => pedido.ID_STATUS_PEDIDO switch
    {
        EStatusPedido.Pago => EResultadoPagamento.PedidoJaPago,
        EStatusPedido.Cancelado => EResultadoPagamento.PedidoCancelado,
        _ => null
    };
}
