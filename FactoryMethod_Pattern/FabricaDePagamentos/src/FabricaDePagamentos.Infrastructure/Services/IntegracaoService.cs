using System.Text.Json;
using System.Threading.Tasks;
using FabricaDePagamentos.Core.Data;
using FabricaDePagamentos.Core.Services.Interfaces;

namespace FabricaDePagamentos.Infrastructure.Services;

public class IntegracaoService : IIntegracaoService
{
    string BASE_URL { get; set; }
    string? ACCESS_TOKEN { get; set; }
    public IntegracaoService()
    {
        BASE_URL = "https://api.mercadopago.com";
        ACCESS_TOKEN = Environment.GetEnvironmentVariable("ACCESS_TOKEN");
    }

    public async Task<PagamentoConsultado?> BuscarPagamento(long idPagamento)
    {
        // GET /v1/payments/{id}
        if (string.IsNullOrWhiteSpace(ACCESS_TOKEN))
            throw new InvalidOperationException("A variável de ambiente ACCESS_TOKEN não está definida.");

        using var clienteHttp = new HttpClient();
        clienteHttp.DefaultRequestHeaders.Add("Authorization", $"Bearer {ACCESS_TOKEN}");

        var res = await clienteHttp.GetAsync($"{BASE_URL}/v1/payments/{idPagamento}");
        res.EnsureSuccessStatusCode();
        var conteudo = await res.Content.ReadAsStringAsync();

        using var json = JsonDocument.Parse(conteudo);
        var raiz = json.RootElement;

        return new PagamentoConsultado(
            Id: raiz.GetProperty("id").GetInt64(),
            Status: raiz.GetProperty("status").GetString(),
            DetalheStatus: raiz.GetProperty("status_detail").GetString(),
            TipoPagamento: raiz.GetProperty("payment_type_id").GetString(),
            MeioPagamento: raiz.GetProperty("payment_method_id").GetString(),
            Parcelas: raiz.GetProperty("installments").GetInt32(),
            ValorTotalPago: raiz.GetProperty("transaction_details").GetProperty("total_paid_amount").GetDecimal());
    }
}