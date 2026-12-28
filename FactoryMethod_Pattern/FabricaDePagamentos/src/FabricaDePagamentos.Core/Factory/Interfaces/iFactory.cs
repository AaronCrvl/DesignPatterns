using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Data.Interfaces;

namespace FabricaDePagamentos.Core.Factory.Interfaces;

public interface iFactory
{
    iProduct CriarPagamento(DadosPagamento dados);
}
