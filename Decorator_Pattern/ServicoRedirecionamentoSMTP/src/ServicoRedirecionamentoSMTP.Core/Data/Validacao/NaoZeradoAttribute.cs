using System.ComponentModel.DataAnnotations;

namespace ServicoRedirecionamentoSMTP.Core.Data.Validacao;

public class NaoZeradoAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if(value == null) return false;
        return Convert.ToDecimal(value) != 0;
    }
}