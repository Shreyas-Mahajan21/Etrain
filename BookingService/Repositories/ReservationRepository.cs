using BookingService.Data;
using BookingService.DTOs;
using BookingService.Models;
using BookingService.Services;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace BookingService.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly BookingDbContext _context;
    private readonly TrainClient _trainClient;
    private readonly EmailClient _emailClient;

    public ReservationRepository(
        BookingDbContext context,
        TrainClient trainClient,
        EmailClient emailClient)
    {
        _context = context;
        _trainClient = trainClient;
        _emailClient = emailClient;
    }

    public async Task<(ReservationOutputDto? output, string? error)> BookAsync(ReservationDto dto, int userId, string userEmail)
    {
        if (!await _trainClient.TrainExists(dto.TrainId))
            return (null, "Train not found");

        if (!await _trainClient.RunsOnDate(dto.TrainId, dto.TravelDate))
            return (null, "Train does not run on this date.");

        if (dto.TravelDate.Date < DateTime.Today)
            return (null, "Cannot book tickets for past dates.");

        var trainDetails = await _trainClient.GetTrainDetails(dto.TrainId);
        var coachesOfType = trainDetails.Coaches.Where(c => c.CoachType == dto.CoachType).ToList();

        if (!coachesOfType.Any())
            return (null, "Invalid coach type.");

        var fare = await _trainClient.GetFare(dto.TrainId, dto.FromStation!, dto.ToStation!, dto.CoachType!);
        var pnr = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

        var reservation = new Reservation
        {
            PNR = pnr,
            UserId = userId,
            TrainId = dto.TrainId,
            TravelDate = dto.TravelDate,
            Status = "Pending",
            TotalAmount = dto.Passengers.Count * fare,
            FromStation = dto.FromStation,
            ToStation = dto.ToStation,
            CoachType = dto.CoachType,
            UserEmail = userEmail,
            Passengers = new List<Passenger>()
        };

        foreach (var pax in dto.Passengers)
        {
            reservation.Passengers.Add(new Passenger
            {
                Name = pax.Name,
                Gender = pax.Gender,
                Age = pax.Age,
                SeatNumber = 0,
                Berth = null,
                CoachType = dto.CoachType
            });
        }

        _context.Reservationss.Add(reservation);
        await _context.SaveChangesAsync();

        var output = new ReservationOutputDto
        {
            PNR = reservation.PNR!,
            Status = reservation.Status!,
            ReservationId = reservation.ReservationId,
            TravelDate = reservation.TravelDate,
            TotalAmount = reservation.TotalAmount,
            Passengers = reservation.Passengers.Select(p => new PassengerOutputDto
            {
                Name = p.Name,
                Gender = p.Gender,
                Age = p.Age,
                SeatNumber = "TBD",
                Berth = null,
                CoachType = dto.CoachType
            }).ToList()
        };

        return (output, null);
    }

    public async Task<Reservation?> GetByPNRAsync(string pnr)
    {
        var res = await _context.Reservationss
            .Include(r => r.Passengers)
            .ThenInclude(p => p.Seat)
            .FirstOrDefaultAsync(r => r.PNR == pnr);

        if (res != null) PopulateSeatData(res.Passengers);
        return res;
    }

    public async Task<(bool success, string? error)> ConfirmAsync(string pnr, decimal paidAmount)
    {
        var res = await _context.Reservationss
            .Include(r => r.Passengers)
            .ThenInclude(p => p.Seat)
            .FirstOrDefaultAsync(r => r.PNR == pnr);

        if (res == null) return (false, "Reservation not found.");
        if (res.Status != "Pending") return (false, $"Reservation is already {res.Status}.");
        if (paidAmount < res.TotalAmount) return (false, $"Insufficient payment. Expected {res.TotalAmount}, received {paidAmount}.");

        var trainDetails = await _trainClient.GetTrainDetails(res.TrainId);
        var coachesOfType = trainDetails.Coaches.Where(c => c.CoachType == res.CoachType).ToList();

        if (!coachesOfType.Any())
            return (false, "Coach type not found.");

        int seatsPerCoach = coachesOfType[0].SeatCount;
        string prefix = GetCoachPrefix(res.CoachType!);

        var seatsInType = await _context.PassengerSeats
            .Where(s => s.Passenger!.Reservation!.TrainId == res.TrainId &&
                        s.Passenger.Reservation.TravelDate == res.TravelDate &&
                        s.CoachType == res.CoachType)
            .ToListAsync();

        int totalBookedInType = seatsInType.Count;
        int coachIndex = (totalBookedInType / seatsPerCoach) + 1;

        if (coachIndex > coachesOfType.Count)
            return (false, "All coaches of this type are full.");

        string coachNumber = $"{prefix}{coachIndex}";
        int bookedInCoach = totalBookedInType % seatsPerCoach;

        if (bookedInCoach + res.Passengers.Count > seatsPerCoach)
            return (false, "Not enough seats available in this coach.");

        // Allocate seats to passengers
        foreach (var p in res.Passengers)
        {
            var (seatIndex, berth) = AssignSeat(res.CoachType!, bookedInCoach);
            p.SeatNumber = seatIndex;
            p.Berth = berth;
            bookedInCoach++;

            _context.PassengerSeats.Add(new PassengerSeat
            {
                PassengerId = p.PassengerId,
                SeatNumber = seatIndex,
                Berth = berth,
                CoachType = res.CoachType
            });
        }

        res.Status = "Confirmed";
        await _context.SaveChangesAsync();

        PopulateSeatData(res.Passengers);

        await _emailClient.SendTicketAsync(new TicketEmailDto
        {
            Email = res.UserEmail!,
            PNR = res.PNR!,
            TrainName = trainDetails.TrainName,
            FromStation = res.FromStation!,
            ToStation = res.ToStation!,
            TravelDate = res.TravelDate,
            CoachType = res.CoachType!,
            Passengers = res.Passengers.Select(p => new PassengerTicketDto
            {
                Name = p.Name!,
                SeatNumber = FormatSeatLabel(coachNumber, p.SeatNumber),
                Berth = p.Berth ?? ""
            }).ToList()
        });

        return (true, null);
    }

    public async Task<(bool success, string? error)> CancelAsync(string pnr, int userId)
    {
        var res = await _context.Reservationss
            .Include(r => r.Passengers)
            .ThenInclude(p => p.Seat)
            .FirstOrDefaultAsync(r => r.PNR == pnr);

        if (res == null) return (false, "Reservation not found.");
        if (res.UserId != userId) return (false, "You are not authorized to cancel this ticket.");
        if (res.Status == "Cancelled") return (false, "Ticket is already cancelled.");
        if (res.Status == "Confirmed" && res.TravelDate.Date <= DateTime.Today.AddDays(1)) return (false, "Cannot cancel within 24 hours of travel.");

        foreach (var p in res.Passengers)
            if (p.Seat != null) _context.PassengerSeats.Remove(p.Seat);

        res.Status = "Cancelled";
        await _context.SaveChangesAsync();

        var trainDetails = await _trainClient.GetTrainDetails(res.TrainId);
        _ = _emailClient.SendCancellationAsync(res.UserEmail!, res.PNR!, trainDetails.TrainName, res.TravelDate);

        return (true, null);
    }

    public async Task<(bool success, string? error)> DeletePendingAsync(string pnr)
    {
        var res = await _context.Reservationss
            .Include(r => r.Passengers)
            .ThenInclude(p => p.Seat)
            .FirstOrDefaultAsync(r => r.PNR == pnr);

        if (res == null) return (false, "Reservation not found.");
        if (res.Status != "Pending") return (false, "Only pending reservations can be deleted.");

        foreach (var p in res.Passengers)
            if (p.Seat != null) _context.PassengerSeats.Remove(p.Seat);

        _context.Reservationss.Remove(res);
        await _context.SaveChangesAsync();

        return (true, null);
    }

    public async Task<List<Reservation>> GetAllAsync()
    {
        var data = await _context.Reservationss
            .Include(r => r.Passengers)
            .ThenInclude(p => p.Seat)
            .ToListAsync();

        foreach (var r in data) PopulateSeatData(r.Passengers);
        return data;
    }

    public async Task<List<Reservation>> GetByUserIdAsync(int userId)
    {
        var data = await _context.Reservationss
            .Where(r => r.UserId == userId)
            .Include(r => r.Passengers)
            .ThenInclude(p => p.Seat)
            .ToListAsync();

        foreach (var r in data) PopulateSeatData(r.Passengers);
        return data;
    }

    public async Task<int> GetBookedSeatCountAsync(int trainId, DateTime date, string coachType) =>
        await _context.PassengerSeats
            .Where(s => s.Passenger!.Reservation!.TrainId == trainId &&
                        s.Passenger.Reservation.TravelDate == date.Date &&
                        s.CoachType == coachType)
            .CountAsync();

    private static void PopulateSeatData(List<Passenger> passengers)
    {
        foreach (var p in passengers)
        {
            if (p.Seat != null)
            {
                p.SeatNumber = p.Seat.SeatNumber;
                p.Berth = p.Seat.Berth;
                p.CoachType = p.Seat.CoachType;
            }
        }
    }

    private static (int seatNumber, string? berth) AssignSeat(string coachType, int bookedInCoach)
    {
        int seatIndex = bookedInCoach + 1;
        bool hasBerth = coachType is "AC" or "2A" or "3A" or "Sleeper";
        string? berth = hasBerth ? (seatIndex % 3) switch { 1 => "Lower", 2 => "Middle", _ => "Upper" } : null;
        return (seatIndex, berth);
    }

    private static string GetCoachPrefix(string coachType) => coachType switch
    {
        "AC" => "A", "2A" => "C", "3A" => "B", "Sleeper" => "S",
        "General" => "G", "CC" => "C", "EC" => "E", _ => "X"
    };

    private static string FormatSeatLabel(string coachNumber, int seatNumber) =>
        $"{coachNumber}-{seatNumber:D2}";
}
