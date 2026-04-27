using BookingService.DTOs;
using BookingService.Repositories;
using BookingService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace BookingService.Controllers
{
    [ApiController]
    [Route("api/reservation")]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationRepository _repo;
        private readonly PaymentClient _paymentClient;
        private readonly IConfiguration _config;

        public ReservationController(IReservationRepository repo, PaymentClient paymentClient, IConfiguration config)
        {
            _repo = repo;
            _paymentClient = paymentClient;
            _config = config;
        }

        [Authorize(Roles = "Passenger")]
        [HttpPost]
        public async Task<IActionResult> Book([FromBody] ReservationDto dto)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var userEmail = User.Identity!.Name!;

            var (output, error) = await _repo.BookAsync(dto, userId, userEmail);
            return error != null ? BadRequest(error) : Ok(output);
        }

        [AllowAnonymous]
        [HttpPost("confirm/{pnr}")]
        public async Task<IActionResult> Confirm(string pnr, [FromBody] ConfirmRequestDto dto)
        {
            var secret = _config["InternalApi:SharedSecret"];
            if (!Request.Headers.TryGetValue("X-Internal-Secret", out var incoming) || incoming != secret)
                return Unauthorized("Invalid internal secret.");

            var (success, error) = await _repo.ConfirmAsync(pnr, dto.PaidAmount);
            return success ? Ok("Ticket confirmed.") : BadRequest(error);
        }

        [Authorize]
        [HttpGet("{pnr}")]
        public async Task<IActionResult> GetByPNR(string pnr)
        {
            var res = await _repo.GetByPNRAsync(pnr);
            return res == null ? NotFound() : Ok(res);
        }

        [Authorize(Roles = "Passenger")]
        [HttpPost("cancel/{pnr}")]
        public async Task<IActionResult> Cancel(string pnr)
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var (success, error) = await _repo.CancelAsync(pnr, userId);
            return success ? Ok("Ticket Cancelled") : BadRequest(error);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

        [Authorize(Roles = "Passenger")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyReservations()
        {
            var userId = int.Parse(User.FindFirst("id")!.Value);
            var reservations = await _repo.GetByUserIdAsync(userId);
            
            var output = new List<ReservationOutputDto>();
            foreach (var r in reservations)
            {
                PaymentOutputDto? payment = null;
                try
                {
                    var paymentResponse = await _paymentClient.GetByReservationIdAsync(r.ReservationId);
                    if (paymentResponse != null)
                    {
                        payment = new PaymentOutputDto
                        {
                            Amount = paymentResponse.Amount,
                            Status = paymentResponse.Status,
                            PaymentDate = paymentResponse.PaymentDate
                        };
                    }
                }
                catch { }
                
                output.Add(new ReservationOutputDto
                {
                    ReservationId = r.ReservationId,
                    PNR = r.PNR!,
                    Status = r.Status!,
                    TravelDate = r.TravelDate,
                    TotalAmount = r.TotalAmount,
                    Passengers = r.Passengers.Select(p => new PassengerOutputDto
                    {
                        Name = p.Name,
                        Gender = p.Gender,
                        Age = p.Age,
                        SeatNumber = p.SeatNumber.ToString(),
                        Berth = p.Berth,
                        CoachType = p.CoachType
                    }).ToList(),
                    Payment = payment
                });
            }
            
            return Ok(output);
        }

        [AllowAnonymous]
        [HttpPost("delete-pending/{pnr}")]
        public async Task<IActionResult> DeletePending(string pnr)
        {
            var (success, error) = await _repo.DeletePendingAsync(pnr);
            return success ? Ok("Pending booking deleted.") : BadRequest(error);
        }

        [AllowAnonymous]
        [HttpGet("availability")]
        public async Task<IActionResult> GetAvailability(int trainId, DateTime date, string coachType)
        {
            if (trainId <= 0) return BadRequest("TrainId must be a positive number.");
            if (date == default || date.Date < DateTime.Today) return BadRequest("A valid present or future date is required.");
            if (string.IsNullOrWhiteSpace(coachType)) return BadRequest("Coach type is required.");

            var validCoachTypes = new[] { "AC", "2A", "3A", "Sleeper", "General", "CC", "EC" };
            if (!validCoachTypes.Contains(coachType)) return BadRequest("Invalid coach type.");

            var booked = await _repo.GetBookedSeatCountAsync(trainId, date, coachType);
            return Ok(new { bookedSeats = booked });
        }
    }
}

public class ConfirmRequestDto
{
    public decimal PaidAmount { get; set; }
}
