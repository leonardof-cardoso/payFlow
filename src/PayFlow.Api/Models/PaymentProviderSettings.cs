namespace PayFlow.Api.Models;

// Configuracao usada para simular quando um provedor esta fora do ar.
// No mundo real isso poderia vir de health check, banco, cache ou monitoramento.
public class PaymentProviderSettings
{
    public bool FastPayAvailable { get; set; } = true;
    public bool SecurePayAvailable { get; set; } = true;
}
