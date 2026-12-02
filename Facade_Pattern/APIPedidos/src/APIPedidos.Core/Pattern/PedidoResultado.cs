using APIPedidos.Core.Domain;

namespace APIPedidos.Core.Pattern;

public class PedidoResultado
{
    public int PedidoId { get; set; }
    public StatusPedido Status { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public string? CodigoRastreio { get; set; }
}
