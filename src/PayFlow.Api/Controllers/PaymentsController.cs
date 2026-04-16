using Microsoft.AspNetCore.Mvc;
using PayFlow.Api.Models;
using PayFlow.Api.Services;

namespace PayFlow.Api.Controllers;

[ApiController]
[Route("payments")]
public sealed class PaymentsController : ControllerBase
{
    private readonly PaymentService _paymentService;

    public PaymentsController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public ActionResult<PaymentResponse> Create(PaymentRequest request)
    {
        try
        {
            // O controller recebe a requisicao e chama o service.
            // A regra de negocio nao fica no controller.
            PaymentResponse response = _paymentService.ProcessPayment(request);
            return Ok(response);
        }
        catch (InvalidOperationException exception)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = exception.Message });
        }
    }
}
