namespace FabricaDePagamentos.Core.Data;

#region Simulando Acesso ao Banco de Dados
public class Pedido
{
    public required string ID_PEDIDO { get; set; }
    public required long NR_PEDIDO { get; set; }
    public EStatusPedido ID_STATUS_PEDIDO { get; set; }
    public void SalvarPedido()
    {
    }
}

public enum EStatusPedido
{
    Pendente = 0,
    Pago = 1,
    Cancelado = 2,
    EnviadoParaGerenciamento = 3
}
#endregion
