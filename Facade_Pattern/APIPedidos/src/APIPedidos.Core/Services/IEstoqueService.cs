namespace APIPedidos.Core.Services;

public interface IEstoqueService
{
    bool Reservar(string sku, int quantidade);
    void Liberar(string sku, int quantidade);
}
