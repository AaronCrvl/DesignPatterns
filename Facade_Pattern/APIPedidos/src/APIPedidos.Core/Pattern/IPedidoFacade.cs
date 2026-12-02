using APIPedidos.Core.Domain;

namespace APIPedidos.Core.Pattern;

public interface IPedidoFacade
{
    PedidoResultado FinalizarPedido(Pedido pedido);
}
