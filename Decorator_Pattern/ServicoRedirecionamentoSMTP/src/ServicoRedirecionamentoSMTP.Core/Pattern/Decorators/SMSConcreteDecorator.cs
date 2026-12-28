// Decoradores concretos: delegam e depois somam o seu próprio comportamento
using MimeKit;
using ServicoRedirecionamentoSMTP.Core.Data;
using ServicoRedirecionamentoSMTP.Core.Pattern.Interfaces;
using ServicoRedirecionamentoSMTP.Core.Integracoes.Mensageria.Interfaces;

namespace ServicoRedirecionamentoSMTP.Core.Pattern.Decorators
{
    public class SMSConcreteDecorator : NotificadorBaseDecorator
    {
        private const string HeaderTelefonesSMS = "X-SMS-Recipients";
        private readonly IMessenger messenger;

        // O envio via SMS é injetado (SMSMessenger na Infrastructure)
        public SMSConcreteDecorator(iNotificador _notificador, IMessenger _messenger) : base(_notificador)
        {
            messenger = _messenger;
        }

        public override async Task<string> CriarMensagemAsync(string Mensagem, string Assunto, string Destinatario, Fatura faturaParaEnviar)
        {            
            var anterior = await base.CriarMensagemAsync(Mensagem, Assunto, Destinatario, faturaParaEnviar);

            var telefones = faturaParaEnviar.Cliente.TelefonesCliente
                .Select(telefone => $"{telefone.DDD}{telefone.Numero}")
                .ToArray();

            var mensagem = new MimeMessage();
            mensagem.Subject = Assunto;
            mensagem.Headers.Add(HeaderTelefonesSMS, string.Join(",", telefones));
            mensagem.Body = new TextPart("plain")
            {
                Text = $"Olá! Você recebeu uma fatura. {Mensagem}"
            };

            var enviado = await ConectarEEnviarAsync(mensagem);
            return anterior + (enviado ? " | Mensagem de SMS enviada." : " | Falha no envio da mensagem de SMS.");
        }

        public override async Task<bool> ConectarEEnviarAsync(MimeMessage mensagemDTO)
        {
            return await messenger.EnviarMensagemAsync(mensagemDTO);
        }
    }
}