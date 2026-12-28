namespace FabricaDePagamentos.Core.Data;

// Só o campo usado da notificação do webhook. Os demais são ignorados na leitura do JSON.
public class DadosNotificacao
{
    public long id { get; set; }
}
