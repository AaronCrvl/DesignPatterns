using FabricaDePagamentos.Core.Data;

namespace FabricaDePagamentos.Core.Services.Interfaces;

// Contrato da integração com a plataforma de pagamentos (Mercado Pago na Infrastructure)
public interface IIntegracaoService
{
    Task<PagamentoConsultado?> BuscarPagamento(long idPagamento);
}
