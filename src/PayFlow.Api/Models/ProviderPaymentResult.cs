namespace PayFlow.Api.Models;

// Resultado simples que os provedores devolvem para o nosso sistema.
// Eu criei esse modelo para nao espalhar os nomes diferentes dos provedores
// dentro da regra principal.
public class ProviderPaymentResult
{
    public string ExternalId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
