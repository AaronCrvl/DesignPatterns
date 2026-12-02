namespace NFSe.Core.Data.DTOs;

public class ViaCEPDTO
{
    public string cep { get; set; } = string.Empty;
    public string logradouro { get; set; } = string.Empty;

    public string complemento { get; set; } = string.Empty;

    public string unidade { get; set; } = string.Empty;

    public string bairro { get; set; } = string.Empty;

    public string localidade { get; set; } = string.Empty;

    public string estado { get; set; } = string.Empty;

    public string ibge { get; set; } = string.Empty;
}