// Decoradores concretos: delegam e depois somam o seu próprio comportamento
using MimeKit;
using ServicoRedirecionamentoSMTP.Core.Data;
using ServicoRedirecionamentoSMTP.Core.Integracoes.Mensageria.Interfaces;
using ServicoRedirecionamentoSMTP.Core.Pattern.Interfaces;

namespace ServicoRedirecionamentoSMTP.Core.Pattern.Decorators
{
    public class SlackConcreteDecorator : NotificadorBaseDecorator
    {
        private readonly IMessenger _messenger;

        // O envio via Slack é injetado (SlackMessenger na Infrastructure)
        public SlackConcreteDecorator(iNotificador notificador, IMessenger messenger) : base(notificador)
        {
            _messenger = messenger;
        }

        public override async Task<string> CriarMensagemAsync(string Mensagem, string Assunto, string Destinatario, Fatura faturaParaEnviar)
        {            
            var anterior = await base.CriarMensagemAsync(Mensagem, Assunto, Destinatario, faturaParaEnviar);

            var mensagem = new MimeMessage
            {
                Subject = Assunto,
                Body = new TextPart("plain")
                {
                    Text = "Olá! Você recebeu uma fatura. "
                }
            };

            var enviado = await this.ConectarEEnviarAsync(mensagem);
            if (enviado)
                return $"{anterior} | Mensagem de Slack enviada.";

            throw new Exception("Erro ao criar DTO da mensagem.");
        }

        public override async Task<bool> ConectarEEnviarAsync(MimeMessage mensagemDTO)
        {
            return await _messenger.EnviarMensagemAsync(mensagemDTO);
        }
    }
}
