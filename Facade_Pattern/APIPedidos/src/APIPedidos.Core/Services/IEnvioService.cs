namespace APIPedidos.Core.Services;

public interface IEnvioService
{
    string AgendarEntrega(string cliente, string endereco);
}
