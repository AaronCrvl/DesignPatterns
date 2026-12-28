using BrTransportes.Application.DTOs;
using BrTransportes.Infrastructure.Pattern.Context;
using BrTransportes.Infrastructure.Pattern.Strategies;
using BrTransportes.Infrastructure.Pattern.Strategies.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSingleton<IFreteStrategy, FreteExpresso>();

var app = builder.Build();
app.UseHttpsRedirection();

app.MapPost("/v1/calcular/frete", (OrcamentoFreteDTO pedido, IFreteStrategy estrategia) =>
{
    var calculadora = new CalculadoraDeFrete(estrategia);

    return calculadora.CalcularFrete(pedido.Peso, pedido.Distancia);
})
.WithName("CalcularFretePedido");

app.Run();
