using NFSe.Core.Data;

namespace NFSe.Infrastructure.Persistence;

#region Simulando Acesso ao Banco de Dados
public class BDExemplo
{
    public IEnumerable<FilaProcessamentoNotas> FilaProcessamentoNotas { get; internal set; } = [];
}
#endregion