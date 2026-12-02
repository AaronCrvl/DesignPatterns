using ServicoRedirecionamentoSMTP.Core.Data;

namespace ServicoRedirecionamentoSMTP.Infrastructure.Persistence;

#region Simulação BD

public class BDExemplo
{
    public IEnumerable<Fatura> faturas { get; set; } = [];
}
#endregion