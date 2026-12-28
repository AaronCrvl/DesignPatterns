using Microsoft.AspNetCore.Mvc;
using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Services.Interfaces;

namespace FabricaDePagamentos.Api.Controllers;

// A notificação não cria pagamento, só atualiza o pedido. Por isso não passa pela fábrica.
[ApiController]
[Route("api/webhooks")]
public class WebHookPagamentos : ControllerBase
{
    private readonly IPagamentoService _pagamentos;
    private readonly ILogger<WebHookPagamentos> _logger;

    public WebHookPagamentos(IPagamentoService pagamentos, ILogger<WebHookPagamentos> logger)
    {
        _pagamentos = pagamentos;
        _logger = logger;
    }

    [HttpPost("receberPagamento")]
    public async Task<IActionResult> ReceberPagamento([FromBody] DadosNotificacao notificacao)
    {
        // outros tipos de aviso não alteram o pedido
        if (notificacao.type != "payment")
            return Ok("Notificação ignorada.");

        var resultado = await _pagamentos.ProcessarNotificacaoAsync(notificacao.data.id);

        // notificação repetida de um pedido já pago também é sucesso
        if (resultado is EResultadoPagamento.Processado or EResultadoPagamento.PedidoJaPago)
            return Ok("Pagamento Recebido.");

        // aviso entendido, mas o pagamento ainda não foi aprovado: o pedido continua como está
        if (resultado is EResultadoPagamento.PagamentoNaoAprovado)
            return Ok("Pagamento ainda não aprovado.");

        // lógica de retry e novos enfileiramentos + consulta na plataforma externa...
        _logger.LogWarning("Notificação {Id} não aplicada: {Resultado}.", notificacao.data.id, resultado);
        return BadRequest("Erro ao receber pagamento.");
    }
}
