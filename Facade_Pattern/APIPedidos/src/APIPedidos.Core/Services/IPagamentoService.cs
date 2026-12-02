namespace APIPedidos.Core.Services;

public interface IPagamentoService
{
    bool Cobrar(string cliente, decimal valor);
}
