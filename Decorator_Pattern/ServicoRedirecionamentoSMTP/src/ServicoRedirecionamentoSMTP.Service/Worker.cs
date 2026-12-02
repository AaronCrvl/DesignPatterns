using System.Collections.Concurrent;
using ServicoRedirecionamentoSMTP.Core.Pattern.Interfaces;
using ServicoRedirecionamentoSMTP.Infrastructure.Persistence;

namespace ServicoRedirecionamentoSMTP.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _escopo;
    private readonly IConfiguration _configuracoes;

    public Worker(ILogger<Worker> logger, IServiceScopeFactory escopo, IConfiguration configuracoes)
    {
        _logger = logger;
        _escopo = escopo;
        _configuracoes = configuracoes;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // intervalo simples de 10 minutos para o background service
        using var timerPeriodo = new PeriodicTimer(new TimeSpan(0, 10, 0));
        do
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }

            var escopo = _escopo.CreateScope();
            var bd = escopo.ServiceProvider.GetRequiredService<BDExemplo>();
            var faturasPendentesParaEnvio = bd.faturas.Where(f => f.pendenteEnvioDocumento);
            var resultados = new ConcurrentBag<string>();

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = 5,// supondo um caso de 5 envios por execução
                CancellationToken = stoppingToken
            };

            await Parallel.ForEachAsync(faturasPendentesParaEnvio, options, async (fatura, cancellationToken) =>
            {
                var destinatario = fatura.Cliente.EmailsCliente.FirstOrDefault()?.Endereco;
                if (string.IsNullOrWhiteSpace(destinatario))
                {
                    _logger.LogWarning("Fatura de {data:yyyy/MM} ignorada: cliente sem e-mail cadastrado.", fatura.DataCriacao);
                    return;
                }

                var componente = escopo.ServiceProvider.GetRequiredService<iNotificador>();
                var res = await componente.CriarMensagemAsync(
                        $"Olá! Segue em anexo os documentos da fatura relativa à {fatura.DataCriacao:yyyy/MM}",
                        $"Fatura - {fatura.DataCriacao:yyyy/MM}",
                        destinatario,
                        fatura
                    );
                resultados.Add(res);
            });
        }
        while (await timerPeriodo.WaitForNextTickAsync(stoppingToken));
    }
}
