using APIPedidos.Core.Domain;
using APIPedidos.Core.Services;

namespace APIPedidos.Core.Pattern;

public class PedidoFacade : IPedidoFacade
{
    private readonly IEstoqueService _estoque;
    private readonly IPagamentoService _pagamento;
    private readonly IEnvioService _envio;
    private readonly INotificacaoService _notificacao;

    public PedidoFacade(
        IEstoqueService estoque,
        IPagamentoService pagamento,
        IEnvioService envio,
        INotificacaoService notificacao)
    {
        _estoque = estoque;
        _pagamento = pagamento;
        _envio = envio;
        _notificacao = notificacao;
    }

    public PedidoResultado FinalizarPedido(Pedido pedido)
    {
        if (pedido.Valor <= 0 || string.IsNullOrWhiteSpace(pedido.Cliente) ||
            string.IsNullOrWhiteSpace(pedido.Descricao) || string.IsNullOrWhiteSpace(pedido.EnderecoEntrega))
        {
            return CriarResultado(pedido, StatusPedido.Cancelado, "Os dados do pedido são inválidos.");
        }

        if (!_estoque.Reservar(pedido.Descricao, 1))
        {
            pedido.Cancelar();
            const string mensagem = "Produto indisponível em estoque.";
            _notificacao.Enviar(pedido.Cliente, mensagem);
            return CriarResultado(pedido, StatusPedido.Cancelado, mensagem);
        }

        // cada etapa concluída empilha a sua compensação
        var compensacoes = new Stack<Action>();
        compensacoes.Push(() => _estoque.Liberar(pedido.Descricao, 1));

        try
        {
            if (!_pagamento.Cobrar(pedido.Cliente, pedido.Valor))
            {
                Compensar(compensacoes);
                pedido.Cancelar();
                const string mensagem = "Pagamento recusado. A reserva de estoque foi liberada.";
                _notificacao.Enviar(pedido.Cliente, mensagem);
                return CriarResultado(pedido, StatusPedido.Cancelado, mensagem);
            }

            compensacoes.Push(() => _pagamento.Estornar(pedido.Cliente, pedido.Valor));
            pedido.ConfirmarPagamento();
            var codigoRastreio = _envio.AgendarEntrega(pedido.Cliente, pedido.EnderecoEntrega);
            pedido.MarcarComoEnviado();
            compensacoes.Clear(); // pedido enviado: não há mais o que desfazer
            const string sucesso = "Pedido aprovado e enviado.";
            _notificacao.Enviar(pedido.Cliente, sucesso);

            return new PedidoResultado
            {
                PedidoId = pedido.Id,
                Status = pedido.Status,
                Mensagem = sucesso,
                CodigoRastreio = codigoRastreio
            };
        }
        catch
        {
            Compensar(compensacoes);
            throw;
        }
    }

    // Desfaz as etapas concluídas, da última para a primeira
    private static void Compensar(Stack<Action> compensacoes)
    {
        while (compensacoes.TryPop(out var desfazer))
            desfazer();
    }

    private static PedidoResultado CriarResultado(Pedido pedido, StatusPedido status, string mensagem) => new()
    {
        PedidoId = pedido.Id,
        Status = status,
        Mensagem = mensagem
    };
}
