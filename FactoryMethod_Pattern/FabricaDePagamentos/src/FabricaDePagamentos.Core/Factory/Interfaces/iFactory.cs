namespace FabricaDePagamentos.Core.Factory.Interfaces;

public interface iFactory
{
    int ConcretizarPagamento(object produto);
}