namespace FabricaDePagamentos.Core.Services.Interfaces;

// Contrato da integração com a plataforma de pagamentos (Mercado Pago na Infrastructure)
public interface IIntegracaoService
{
    Task<object?> BuscarPagamento(long idPagamento);
}
