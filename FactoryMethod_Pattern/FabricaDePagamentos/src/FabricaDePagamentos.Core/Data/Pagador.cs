using FabricaDePagamentos.Core.Data.Interfaces;

namespace FabricaDePagamentos.Core.Data;

public class Pagador : iPayer
{
    public string email { get; set; }
    public iIdentification? identification { get; set; }

    public Pagador(DadosPagador dados)
    {
        if (string.IsNullOrWhiteSpace(dados.email))
            throw new ArgumentException("O e-mail do pagador é obrigatório.");

        email = dados.email;
        identification = dados.identification;
    }
}

public class Identificacao : iIdentification
{
    public string type { get; set; } = "";
    public string number { get; set; } = "";
}
