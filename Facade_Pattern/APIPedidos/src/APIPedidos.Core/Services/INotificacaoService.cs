namespace APIPedidos.Core.Services;

public interface INotificacaoService
{
    void Enviar(string cliente, string mensagem);
}
