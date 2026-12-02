using FabricaDePagamentos.Core.Data;

namespace FabricaDePagamentos.Core.Repositorios.Interfaces;

// Contrato de acesso aos pedidos (simulado pelo BDExemplo na Infrastructure)
public interface IPedidoRepositorio : IDisposable
{
    IEnumerable<Pedido> Pedidos { get; }
}
