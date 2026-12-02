using NFSe.Core.Data.Interfaces;

namespace NFSe.Core.Data;

public class Tomador : IParteNota
{
    public string TX_CNPJ { get; set; } = string.Empty;
    public string TX_INSCRICAO_MUNICIPAL { get; set; } = string.Empty;
    public string TX_RAZAO_SOCIAL { get; set; } = string.Empty;
    public string TX_CODIGO_CIDADE { get; set; } = string.Empty;
    public string TX_EMAIL { get; set; } = "teste@BuilderPattern@algummail.com";
    public string TX_TELEFONE { get; set; } = "0319999999";
    public required Localidade OBJ_LOCALIDADE { get; set; }
}