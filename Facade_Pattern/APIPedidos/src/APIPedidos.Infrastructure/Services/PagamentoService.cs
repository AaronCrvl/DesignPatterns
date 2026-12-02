using APIPedidos.Core.Services;

namespace APIPedidos.Infrastructure.Services;

public class PagamentoService : IPagamentoService
{
    public bool Cobrar(string cliente, decimal valor)
    {
        return !string.IsNullOrWhiteSpace(cliente) && valor > 0;
    }
}
