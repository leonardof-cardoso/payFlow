using Microsoft.Extensions.Options;
using PayFlow.Api.Models;
using System.Text.Json.Serialization;

namespace PayFlow.Api.Providers;

// Essa classe simula a integracao com o provedor FastPay.
// Deixei separada porque o FastPay tem payload e resposta proprios.
public class FastPayProvider
{
    private readonly PaymentProviderSettings _settings;

    public FastPayProvider(IOptions<PaymentProviderSettings> settings)
    {
        _settings = settings.Value;
    }

    public string Name => "FastPay";

    // Essa propriedade simula se o provedor esta disponivel.
    public bool IsAvailable => _settings.FastPayAvailable;

    // FastPay cobra 3,49% sobre o valor.
    public decimal CalculateFee(decimal amount)
    {
        decimal fee = amount * 0.0349m;
        return RoundMoneyUp(fee);
    }

    public ProviderPaymentResult Pay(decimal amount, string currency)
    {
        // Aqui eu monto o payload no formato que o FastPay espera.
        // O objeto nao e enviado de verdade porque o desafio nao forneceu URL externa.
        var payload = new FastPayPayload
        {
            TransactionAmount = amount,
            Currency = currency,
            Payer = new FastPayPayer { Email = "cliente@teste.com" },
            Installments = 1,
            Description = "Compra via FastPay"
        };

        // Aqui eu simulo a resposta que viria do FastPay.
        var fastPayResponse = new FastPayResponse
        {
            Id = "FP-884512",
            Status = "approved",
            StatusDetail = "Pagamento aprovado"
        };

        // Aqui eu traduzo a resposta do FastPay para o formato interno do PayFlow.
        return new ProviderPaymentResult
        {
            ExternalId = fastPayResponse.Id,
            Status = fastPayResponse.Status
        };
    }

    // Arredondo a taxa para cima para nao cobrar menos que o calculado.
    private static decimal RoundMoneyUp(decimal value)
    {
        return Math.Ceiling(value * 100) / 100;
    }
}

// Classes abaixo representam o contrato especifico do FastPay.
// Usei JsonPropertyName para deixar claro o nome do campo no JSON externo.
public class FastPayPayload
{
    [JsonPropertyName("transaction_amount")]
    public decimal TransactionAmount { get; set; }

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    [JsonPropertyName("payer")]
    public FastPayPayer Payer { get; set; } = new();

    [JsonPropertyName("installments")]
    public int Installments { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}

public class FastPayPayer
{
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}

public class FastPayResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("status_detail")]
    public string StatusDetail { get; set; } = string.Empty;
}
