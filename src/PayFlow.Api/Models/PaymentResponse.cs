namespace PayFlow.Api.Models;

// Esse e o modelo padrao que a nossa API devolve.
// Repare que ele nao depende do formato do FastPay nem do SecurePay.
public class PaymentResponse
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Provider { get; set; } = string.Empty;
    public decimal GrossAmount { get; set; }
    public decimal Fee { get; set; }
    public decimal NetAmount { get; set; }
}
