using System.Reflection;
using System.Text;

const string applicationName = "PerformanceWatcher";
var logPath = Path.GetFullPath(args.Length > 0 ? args[0] : "performance-watcher.log");
var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0";

if (OperatingSystem.IsWindows())
    Console.Title = applicationName;

Console.WriteLine("========================================");
Console.WriteLine($"  {applicationName}");
Console.WriteLine($"  Versao: {version}");
Console.WriteLine("  Criado por: Aaron");
Console.WriteLine($"  Arquivo monitorado: {logPath}");
Console.WriteLine("  Pressione Ctrl+C para sair.");
Console.WriteLine("========================================");
Console.WriteLine("Aguardando registros...");

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

try
{
    await FollowLogAsync(logPath, cancellation.Token);
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    Console.WriteLine("Monitoramento encerrado.");
}

static async Task FollowLogAsync(string path, CancellationToken cancellationToken)
{
    StreamReader? reader = null;

    try
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            if (reader is null)
            {
                if (!File.Exists(path))
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
                    continue;
                }

                var stream = new FileStream(
                    path,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                reader = new StreamReader(stream, Encoding.UTF8);
                Console.WriteLine("Arquivo encontrado. Exibindo registros:");
            }

            var line = await reader.ReadLineAsync(cancellationToken);
            if (line is not null)
            {
                Console.WriteLine(line);
                continue;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(250), cancellationToken);
        }
    }
    finally
    {
        reader?.Dispose();
    }
}
