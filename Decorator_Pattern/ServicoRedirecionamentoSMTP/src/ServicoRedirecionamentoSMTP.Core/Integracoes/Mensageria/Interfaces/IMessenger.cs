using MimeKit;

namespace ServicoRedirecionamentoSMTP.Core.Integracoes.Mensageria.Interfaces;

// Contrato de envio de cada canal. As implementações concretas (SMTP, SMS, WhatsApp, Slack)
// ficam na Infrastructure e são injetadas no componente e nos decorators.
public interface IMessenger
{
    Task<bool> EnviarMensagemAsync(MimeMessage mensagem);
}
