namespace NFSe.Core.Data;

#region Simulando Acesso ao Banco de Dados
public class FilaProcessamentoNotas
{
    public string Status { get; set; } = string.Empty;

    public string? MensagemErro { get; set; }

    public DateTime DataEnvio { get; set; }

    public required NFSeNacional nota { get; set; }
}
#endregion