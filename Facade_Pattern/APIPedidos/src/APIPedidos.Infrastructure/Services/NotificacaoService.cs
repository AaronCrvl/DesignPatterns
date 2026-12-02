using APIPedidos.Core.Services;

namespace APIPedidos.Infrastructure.Services;

public class NotificacaoService : INotificacaoService
{
    public void Enviar(string cliente, string mensagem)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cliente);
        ArgumentException.ThrowIfNullOrWhiteSpace(mensagem);
    }
}
