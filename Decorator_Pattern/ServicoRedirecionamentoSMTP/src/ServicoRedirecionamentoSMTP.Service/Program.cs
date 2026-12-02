using ServicoRedirecionamentoSMTP.Core.Pattern.Components;
using ServicoRedirecionamentoSMTP.Core.Pattern.Interfaces;
using ServicoRedirecionamentoSMTP.Infrastructure.Integracoes.Mensageria.Email;
using ServicoRedirecionamentoSMTP.Infrastructure.Persistence;
using ServicoRedirecionamentoSMTP.Service;

var builder = Host.CreateDefaultBuilder(args)
    .UseWindowsService(options =>
    {
        options.ServiceName = "ServicoRedirecionamentoSMTP";
    })
    .ConfigureServices((hostContext, services) =>
    {
        services.AddSingleton<BDExemplo>();

        // Composição do Decorator: cada camada recebe o notificador anterior e o seu messenger.
        // Para empilhar canais, basta envolver o componente, por exemplo:
        //   new SlackConcreteDecorator(
        //       new WhatsAppConcreteDecorator(
        //           new SMSConcreteDecorator(email, new SMSMessenger(config)),
        //           new WhatsAppMessenger(config)),
        //       new SlackMessenger(config));
        services.AddTransient<iNotificador>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();
            return new EmailComponent(config, new SmtpMessenger(config));
        });

        services.AddHostedService<Worker>();
    });

builder.Build().Run();