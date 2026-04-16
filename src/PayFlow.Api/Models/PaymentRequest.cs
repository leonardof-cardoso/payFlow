using System.ComponentModel.DataAnnotations;

namespace PayFlow.Api.Models;

// Esse e o modelo que a nossa API recebe no POST /payments.
// Ele representa apenas o que o cliente da nossa API precisa mandar.
public class PaymentRequest
{
    // O valor precisa ser maior que zero.
    // Se vier zero ou negativo, o ASP.NET ja retorna erro 400 automaticamente.
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    // Neste desafio usamos BRL, mas deixei como campo para seguir o payload pedido.
    [Required]
    public string Currency { get; set; } = "BRL";
}
