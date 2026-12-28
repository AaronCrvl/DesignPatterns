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
    public IActionResult ReceberPagamento([FromBody] DadosNotificacao notificacao)
    {
        var resultado = _pagamentos.ProcessarNotificacao(notificacao.id);

        // notificação repetida de um pedido já pago também é sucesso
        if (resultado is EResultadoPagamento.Processado or EResultadoPagamento.PedidoJaPago)
            return Ok("Pagamento Recebido.");

        // lógica de retry e novos enfileiramentos + consulta na plataforma externa...
        _logger.LogWarning("Notificação {Id} não aplicada: {Resultado}.", notificacao.id, resultado);
        return BadRequest("Erro ao receber pagamento.");
    }
}
