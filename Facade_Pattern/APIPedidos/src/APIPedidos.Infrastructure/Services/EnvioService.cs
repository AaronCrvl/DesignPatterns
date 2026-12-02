using APIPedidos.Core.Services;

namespace APIPedidos.Infrastructure.Services;

public class EnvioService : IEnvioService
{
    public string AgendarEntrega(string cliente, string endereco)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cliente);
        ArgumentException.ThrowIfNullOrWhiteSpace(endereco);
        return $"BR{Guid.NewGuid():N}"[..14].ToUpperInvariant();
    }
}
