using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Microsoft.Extensions.Configuration;
using ServicoRedirecionamentoSMTP.Core.Integracoes.Mensageria.Interfaces;

namespace ServicoRedirecionamentoSMTP.Infrastructure.Integracoes.Mensageria.Email;

public class SmtpMessenger : IMessenger
{
    private readonly IConfiguration configuracoesAplicacao;

    public SmtpMessenger(IConfiguration _config)
    {
        configuracoesAplicacao = _config;
    }

    public async Task<bool> EnviarMensagemAsync(MimeMessage mensagemDTO)
    {
        try
        {
            var servidorSMTP = configuracoesAplicacao["SMTP:Host"];
            var portaTexto = configuracoesAplicacao["SMTP:Porta"];
            var utilizaSSLTexto = configuracoesAplicacao["SMTP:UtilizaSSL"];
            var usuario = configuracoesAplicacao["SMTP:UserName"];
            var senha = configuracoesAplicacao["SMTP:Password"];
            var utilizaSSL = bool.TryParse(utilizaSSLTexto, out var sslConfigurado) && sslConfigurado;

            if (string.IsNullOrWhiteSpace(servidorSMTP))
                throw new InvalidOperationException("A configuração SMTP:Host não foi definida.");
            if (!int.TryParse(portaTexto, out var portaSMTP))
                throw new InvalidOperationException("A configuração SMTP:Porta é inválida.");
            if (string.IsNullOrWhiteSpace(usuario))
                throw new InvalidOperationException("A configuração SMTP:UserName não foi definida.");

            using var client = new SmtpClient();
            await client.ConnectAsync(
                servidorSMTP,
                portaSMTP,
                utilizaSSL ? SecureSocketOptions.StartTls : SecureSocketOptions.None);

            if (!string.IsNullOrEmpty(senha))
                await client.AuthenticateAsync(usuario, senha);

            var resultadoEnvio = await client.SendAsync(new SmtpSendRequest(mensagemDTO));
            await client.DisconnectAsync(true);

            if(resultadoEnvio.AcceptedRecipients.Any() && !resultadoEnvio.RejectedRecipients.Any())
                return true;

            throw new InvalidOperationException("Não foi possível enviar a mensagem por e-mail. Problemas de conexão e envio.");
        }
        catch (Exception e)
        {
            throw new InvalidOperationException("Falha ao enviar mensagem via SMTP.", e);
        }
    }
}
