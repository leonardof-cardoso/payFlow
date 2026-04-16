using PayFlow.Api.Models;
using PayFlow.Api.Providers;

namespace PayFlow.Api.Services;

// O service e onde fica a regra de negocio.
// O controller so recebe HTTP; quem decide provedor, taxa e fallback e esta classe.
public class PaymentService
{
    private readonly FastPayProvider _fastPayProvider;
    private readonly SecurePayProvider _securePayProvider;

    // Como nao estamos usando banco de dados, gero o ID em memoria.
    // Em um projeto real esse ID viria do banco.
    private static int _nextPaymentId = 0;

    public PaymentService(
        FastPayProvider fastPayProvider,
        SecurePayProvider securePayProvider)
    {
        _fastPayProvider = fastPayProvider;
        _securePayProvider = securePayProvider;
    }

    public PaymentResponse ProcessPayment(PaymentRequest request)
    {
        // Primeiro eu arredondo o valor bruto para duas casas.
        decimal grossAmount = RoundMoney(request.Amount);

        // Pela regra do desafio:
        // menor que 100 usa FastPay;
        // maior ou igual a 100 usa SecurePay.
        bool shouldUseFastPay = grossAmount < 100;

        if (shouldUseFastPay)
        {
            // Tenta FastPay primeiro, porque ele e o provedor preferido nesse valor.
            if (_fastPayProvider.IsAvailable)
            {
                return CreatePaymentResponse(grossAmount, _fastPayProvider.Name, _fastPayProvider.CalculateFee(grossAmount),
                    _fastPayProvider.Pay(grossAmount, request.Currency));
            }

            // Se FastPay estiver indisponivel, tenta SecurePay.
            if (_securePayProvider.IsAvailable)
            {
                return CreatePaymentResponse(grossAmount, _securePayProvider.Name, _securePayProvider.CalculateFee(grossAmount),
                    _securePayProvider.Pay(grossAmount, request.Currency));
            }
        }
        else
        {
            // Tenta SecurePay primeiro, porque ele e o provedor preferido nesse valor.
            if (_securePayProvider.IsAvailable)
            {
                return CreatePaymentResponse(grossAmount, _securePayProvider.Name, _securePayProvider.CalculateFee(grossAmount),
                    _securePayProvider.Pay(grossAmount, request.Currency));
            }

            // Se SecurePay estiver indisponivel, tenta FastPay.
            if (_fastPayProvider.IsAvailable)
            {
                return CreatePaymentResponse(grossAmount, _fastPayProvider.Name, _fastPayProvider.CalculateFee(grossAmount),
                    _fastPayProvider.Pay(grossAmount, request.Currency));
            }
        }

        // Se chegou aqui, nenhum provedor esta disponivel.
        throw new InvalidOperationException("No payment provider is available.");
    }

    private static PaymentResponse CreatePaymentResponse(
        decimal grossAmount,
        string providerName,
        decimal fee,
        ProviderPaymentResult providerResult)
    {
        decimal netAmount = RoundMoney(grossAmount - fee);

        return new PaymentResponse
        {
            Id = Interlocked.Increment(ref _nextPaymentId),
            ExternalId = providerResult.ExternalId,
            Status = providerResult.Status,
            Provider = providerName,
            GrossAmount = grossAmount,
            Fee = fee,
            NetAmount = netAmount
        };
    }

    private static decimal RoundMoney(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
