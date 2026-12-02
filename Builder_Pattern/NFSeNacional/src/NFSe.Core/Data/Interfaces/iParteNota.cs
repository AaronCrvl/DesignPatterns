namespace NFSe.Core.Data.Interfaces;

public interface IParteNota
{
    string TX_CNPJ { get; set; }
    string TX_INSCRICAO_MUNICIPAL { get; set; }
    string TX_RAZAO_SOCIAL { get; set; }
    string TX_CODIGO_CIDADE { get; set; }
    string TX_EMAIL { get; set; }
    string TX_TELEFONE { get; set; }
}