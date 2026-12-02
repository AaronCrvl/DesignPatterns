// Decorador base: É um Notificador e TEM um Notificador (agregação)
// Esta classe tem a função única de executar a sua funcionalidade base, sem levar em conta a demais
using MimeKit;
using Microsoft.Extensions.Configuration;
using ServicoRedirecionamentoSMTP.Core.Data;
using ServicoRedirecionamentoSMTP.Core.Integracoes.Mensageria.Interfaces;
using ServicoRedirecionamentoSMTP.Core.Pattern.Interfaces;

// TODO:
//  - Incorporar um cenário real de mensagem de fatura
namespace ServicoRedirecionamentoSMTP.Core.Pattern.Components
{
    public class EmailComponent : iNotificador
    {
        private readonly IConfiguration configuracoesAplicacao;
        private readonly IMessenger messenger;

        // O envio por SMTP é injetado (SmtpMessenger na Infrastructure)
        public EmailComponent(IConfiguration _config, IMessenger _messenger)
        {
            configuracoesAplicacao = _config;
            messenger = _messenger;
        }

        public async Task<string> CriarMensagemAsync(string Mensagem, string Assunto, string Destinatario, Fatura faturaParaEnviar)
        {
            var remetente = configuracoesAplicacao["SMTP:UserName"];
            if (string.IsNullOrWhiteSpace(remetente))
                throw new InvalidOperationException("A configuração SMTP:UserName não foi definida.");

            var mensagem = new MimeMessage();
            mensagem.From.Add(new MailboxAddress("Remetente", remetente));
            mensagem.To.Add(new MailboxAddress("Destinatário", Destinatario));
            mensagem.Subject = Assunto;
            mensagem.Body = new TextPart("plain") { Text = Mensagem };

            var foiEnviado = await ConectarEEnviarAsync(mensagem);
            if (foiEnviado)
                return "Mensagem enviada via e-mail";

            throw new InvalidOperationException("Não foi possível enviar a mensagem por e-mail. Problemas de configuração de mensagem.");
        }

        public async Task<bool> ConectarEEnviarAsync(MimeMessage mensagemDTO)
        {
            return await messenger.EnviarMensagemAsync(mensagemDTO);
        }
    }
}
