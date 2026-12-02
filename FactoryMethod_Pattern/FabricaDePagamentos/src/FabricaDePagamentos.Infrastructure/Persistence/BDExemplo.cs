using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Repositorios.Interfaces;

namespace FabricaDePagamentos.Infrastructure.Persistence;

#region Simulando Acesso ao Banco de Dados
internal class BDExemplo : IPedidoRepositorio
{
    public required IEnumerable<Pedido> Pedidos { get; internal set; }
    public void Dispose()
    {
    }
}
#endregion
