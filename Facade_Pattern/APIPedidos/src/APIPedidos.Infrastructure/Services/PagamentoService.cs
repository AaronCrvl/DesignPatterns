using APIPedidos.Core.Services;

namespace APIPedidos.Infrastructure.Services;

public class PagamentoService : IPagamentoService
{
    public bool Cobrar(string cliente, decimal valor)
    {
        return !string.IsNullOrWhiteSpace(cliente) && valor > 0;
    }

    // Simulado: aqui entra a chamada de estorno do gateway de pagamento
    public void Estornar(string cliente, decimal valor)
    {
    }
}
