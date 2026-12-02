using Microsoft.Extensions.DependencyInjection;
using FabricaDePagamentos.Core.Repositorios.Interfaces;
using FabricaDePagamentos.Core.Services.Interfaces;
using FabricaDePagamentos.Infrastructure.Persistence;
using FabricaDePagamentos.Infrastructure.Services;

namespace FabricaDePagamentos.Infrastructure;

// Registra as implementações da Infrastructure para os contratos do Core
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IIntegracaoService, IntegracaoService>();
        services.AddScoped<IPedidoRepositorio>(_ => new BDExemplo { Pedidos = [] });
        return services;
    }
}
