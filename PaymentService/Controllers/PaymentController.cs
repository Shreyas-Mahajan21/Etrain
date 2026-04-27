using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Dtos;
using PaymentService.Repositories;
using PaymentService.Services;

namespace PaymentService.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentRepository _repo;
    private readonly BookingClient _bookingClient;

    public PaymentController(IPaymentRepository repo, BookingClient bookingClient)
    {
        _repo = repo;
        _bookingClient = bookingClient;
    }

    [Authorize(Roles = "Passenger")]
    [HttpPost]
    public async Task<IActionResult> Pay([FromBody] PaymentRequestDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var payment = _repo.ProcessPayment(dto.ReservationId, dto.Amount);

        if (payment.Status == "Success")
            await _bookingClient.ConfirmReservationAsync(dto.PNR, dto.Amount);

        return Ok(payment);
    }

    [AllowAnonymous]
    [HttpGet("{reservationId}")]
    public IActionResult GetByReservationId(int reservationId)
    {
        var payment = _repo.GetByReservationId(reservationId);
        return payment == null ? NotFound() : Ok(payment);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());
}
