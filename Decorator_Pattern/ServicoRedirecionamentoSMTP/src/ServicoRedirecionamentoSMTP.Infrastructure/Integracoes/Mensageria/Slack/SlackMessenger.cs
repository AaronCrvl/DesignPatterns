using MimeKit;
using SlackBotMessages;
using SlackBotMessages.Models;
using Microsoft.Extensions.Configuration;
using ServicoRedirecionamentoSMTP.Core.Integracoes.Mensageria.Interfaces;

namespace ServicoRedirecionamentoSMTP.Infrastructure.Integracoes.Mensageria.Slack;

public class SlackMessenger : IMessenger
{
    private readonly IConfiguration _config;

    public SlackMessenger(IConfiguration config)
    {
        _config = config;
    }

    public async Task<bool> EnviarMensagemAsync(MimeMessage mensagemDTO)
    {
        try
        {
            var slackURL = this._config["Integrações:Slack:SlackUrl"]?.ToString() ?? "";
            if (string.IsNullOrEmpty(slackURL))
                throw new InvalidDataException("Configure a URL do seu canal do Slack nos arquivos.");

            var textoMensagem = (mensagemDTO.Body as TextPart)?.Text ?? "";
            var client = new SbmClient(slackURL);
            var slackMessage = new Message
            {
                Text = textoMensagem,
                Channel = mensagemDTO.Subject,
            };

            var resultado = await client.SendAsync(slackMessage);
            if (resultado.Contains("success"))
                return true;

            throw new Exception("Erro ao se conectar e enviar mensagem via Slack.");
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }
}
