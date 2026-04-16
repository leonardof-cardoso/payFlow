using Microsoft.Extensions.Options;
using PayFlow.Api.Models;
using PayFlow.Api.Providers;
using PayFlow.Api.Services;

namespace PayFlow.Tests;

public class PaymentServiceTests
{
    [Fact]
    public void ProcessPayment_WhenAmountIsLowerThan100_UsesFastPay()
    {
        // Arrange: preparo o service com os dois provedores disponiveis.
        PaymentService service = CreateService();

        // Act: executo um pagamento abaixo de 100 reais.
        PaymentResponse response = service.ProcessPayment(new PaymentRequest
        {
            Amount = 80m,
            Currency = "BRL"
        });

        // Assert: verifico se usou FastPay e calculou os valores corretamente.
        Assert.Equal("FastPay", response.Provider);
        Assert.Equal("FP-884512", response.ExternalId);
        Assert.Equal("approved", response.Status);
        Assert.Equal(80m, response.GrossAmount);
        Assert.Equal(2.80m, response.Fee);
        Assert.Equal(77.20m, response.NetAmount);
    }

    [Fact]
    public void ProcessPayment_WhenAmountIs100OrMore_UsesSecurePay()
    {
        PaymentService service = CreateService();

        PaymentResponse response = service.ProcessPayment(new PaymentRequest
        {
            Amount = 120.50m,
            Currency = "BRL"
        });

        Assert.Equal("SecurePay", response.Provider);
        Assert.Equal("SP-19283", response.ExternalId);
        Assert.Equal("approved", response.Status);
        Assert.Equal(120.50m, response.GrossAmount);
        Assert.Equal(4.01m, response.Fee);
        Assert.Equal(116.49m, response.NetAmount);
    }

    [Fact]
    public void ProcessPayment_WhenSecurePayIsDown_UsesFastPayAsFallback()
    {
        // SecurePay indisponivel, FastPay disponivel.
        PaymentService service = CreateService(securePayAvailable: false);

        PaymentResponse response = service.ProcessPayment(new PaymentRequest
        {
            Amount = 120.50m,
            Currency = "BRL"
        });

        Assert.Equal("FastPay", response.Provider);
        Assert.Equal("FP-884512", response.ExternalId);
        Assert.Equal(4.21m, response.Fee);
        Assert.Equal(116.29m, response.NetAmount);
    }

    [Fact]
    public void ProcessPayment_WhenFastPayIsDown_UsesSecurePayAsFallback()
    {
        // FastPay indisponivel, SecurePay disponivel.
        PaymentService service = CreateService(fastPayAvailable: false);

        PaymentResponse response = service.ProcessPayment(new PaymentRequest
        {
            Amount = 80m,
            Currency = "BRL"
        });

        Assert.Equal("SecurePay", response.Provider);
        Assert.Equal("SP-19283", response.ExternalId);
        Assert.Equal(2.80m, response.Fee);
        Assert.Equal(77.20m, response.NetAmount);
    }

    [Fact]
    public void ProcessPayment_WhenBothProvidersAreDown_ThrowsError()
    {
        PaymentService service = CreateService(
            fastPayAvailable: false,
            securePayAvailable: false);

        Assert.Throws<InvalidOperationException>(() =>
            service.ProcessPayment(new PaymentRequest
            {
                Amount = 80m,
                Currency = "BRL"
            }));
    }

    private static PaymentService CreateService(
        bool fastPayAvailable = true,
        bool securePayAvailable = true)
    {
        // Aqui eu crio a configuracao dos provedores para cada teste.
        var settings = Options.Create(new PaymentProviderSettings
        {
            FastPayAvailable = fastPayAvailable,
            SecurePayAvailable = securePayAvailable
        });

        // Crio os provedores manualmente porque no teste nao preciso subir a API inteira.
        var fastPayProvider = new FastPayProvider(settings);
        var securePayProvider = new SecurePayProvider(settings);

        return new PaymentService(fastPayProvider, securePayProvider);
    }
}
