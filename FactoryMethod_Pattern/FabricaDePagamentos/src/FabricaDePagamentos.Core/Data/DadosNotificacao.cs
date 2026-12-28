namespace FabricaDePagamentos.Core.Data;

// Só os campos usados da notificação do webhook. Os demais são ignorados na leitura do JSON.
// O id da raiz identifica a notificação. O id do pagamento vem em data.id.
public class DadosNotificacao
{
    public string? type { get; set; }
    public required DadosNotificacaoPagamento data { get; set; }
}

public class DadosNotificacaoPagamento
{
    public long id { get; set; }
}
