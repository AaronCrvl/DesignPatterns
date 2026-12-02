//Interface comum: cliente e decoradores falam a mesma língua
using MimeKit;
using ServicoRedirecionamentoSMTP.Core.Data;

namespace ServicoRedirecionamentoSMTP.Core.Pattern.Interfaces;

public interface iNotificador
{
    Task<string> CriarMensagemAsync(string Mensagem, string Assunto, string Destinatario, Fatura faturaParaEnviar);
    Task<bool> ConectarEEnviarAsync(MimeMessage mensagemDTO);
}