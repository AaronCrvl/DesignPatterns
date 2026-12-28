using Microsoft.AspNetCore.Mvc;
using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Factory.Interfaces;
using FabricaDePagamentos.Core.Services.Interfaces;

namespace FabricaDePagamentos.Api.Controllers;

[ApiController]
[Route("api/v1")]
public class ApiPagamentos : ControllerBase
{
    private readonly iFactory _factory;
    private readonly IPagamentoService _pagamentos;
    private readonly ILogger<ApiPagamentos> _logger;

    public ApiPagamentos(iFactory factory, IPagamentoService pagamentos, ILogger<ApiPagamentos> logger)
    {
        _factory = factory;
        _pagamentos = pagamentos;
        _logger = logger;
    }

    [HttpPost("receberPagamento")]
    public async Task<IActionResult> ReceberPagamento([FromBody] DadosPagamento dados)
    {
        try
        {
            // 1. a fábrica cria o objeto  2. o serviço usa o objeto criado
            var pagamento = _factory.CriarPagamento(dados);
            var resultado = await _pagamentos.ProcessarPagamentoAsync(pagamento);

            return resultado switch
            {
                EResultadoPagamento.Processado => Ok(new { message = "Pagamento enviado para a plataforma.", tipo = pagamento.payment_type_id }),
                EResultadoPagamento.PedidoJaPago => Ok(new { message = "O pedido já está pago." }),
                EResultadoPagamento.PedidoCancelado => Conflict(new { message = "O pedido está cancelado." }),
                _ => NotFound(new { message = $"Pedido {pagamento.orderId} não encontrado." })
            };
        }
        catch (ArgumentException e)
        {
            // dados inválidos ou tipo de pagamento desconhecido
            _logger.LogWarning(e, "Pagamento recusado na criação.");
            return BadRequest(new { message = e.Message });
        }
    }
}
