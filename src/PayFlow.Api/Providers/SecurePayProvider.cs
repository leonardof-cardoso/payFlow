using Microsoft.Extensions.Options;
using PayFlow.Api.Models;
using System.Text.Json.Serialization;

namespace PayFlow.Api.Providers;

// Essa classe simula a integracao com o provedor SecurePay.
// Ela fica separada porque o SecurePay usa amount_cents e nomes diferentes.
public class SecurePayProvider
{
    private readonly PaymentProviderSettings _settings;

    public SecurePayProvider(IOptions<PaymentProviderSettings> settings)
    {
        _settings = settings.Value;
    }

    public string Name => "SecurePay";

    // Essa propriedade simula se o provedor esta disponivel.
    public bool IsAvailable => _settings.SecurePayAvailable;

    // SecurePay cobra 2,99% mais R$ 0,40 fixo.
    public decimal CalculateFee(decimal amount)
    {
        decimal fee = (amount * 0.0299m) + 0.40m;
        return RoundMoneyUp(fee);
    }

    public ProviderPaymentResult Pay(decimal amount, string currency)
    {
        // O SecurePay recebe o valor em centavos.
        int amountInCents = ConvertToCents(amount);

        // Aqui eu monto o payload no formato do SecurePay.
        var payload = new SecurePayPayload
        {
            AmountCents = amountInCents,
            CurrencyCode = currency,
            ClientReference = "ORD-20251022"
        };

        // Aqui eu simulo a resposta que viria do SecurePay.
        var securePayResponse = new SecurePayResponse
        {
            TransactionId = "SP-19283",
            Result = "success"
        };

        // Aqui eu traduzo "success" para o status padrao da nossa API.
        return new ProviderPaymentResult
        {
            ExternalId = securePayResponse.TransactionId,
            Status = securePayResponse.Result == "success" ? "approved" : "rejected"
        };
    }

    private static int ConvertToCents(decimal amount)
    {
        return (int)(amount * 100);
    }

    // Arredondo a taxa para cima para bater com o exemplo do desafio.
    private static decimal RoundMoneyUp(decimal value)
    {
        return Math.Ceiling(value * 100) / 100;
    }
}

// Classes abaixo representam o contrato especifico do SecurePay.
public class SecurePayPayload
{
    [JsonPropertyName("amount_cents")]
    public int AmountCents { get; set; }

    [JsonPropertyName("currency_code")]
    public string CurrencyCode { get; set; } = string.Empty;

    [JsonPropertyName("client_reference")]
    public string ClientReference { get; set; } = string.Empty;
}

public class SecurePayResponse
{
    [JsonPropertyName("transaction_id")]
    public string TransactionId { get; set; } = string.Empty;

    [JsonPropertyName("result")]
    public string Result { get; set; } = string.Empty;
}
