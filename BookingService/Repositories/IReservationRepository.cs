using BookingService.DTOs;
using BookingService.Models;
using BookingService.Services;
using Shared.DTOs;

namespace BookingService.Repositories;

public interface IReservationRepository
{
    Task<(ReservationOutputDto? output, string? error)> BookAsync(ReservationDto dto, int userId, string userEmail);
    Task<(bool success, string? error)> ConfirmAsync(string pnr, decimal paidAmount);
    Task<Reservation?> GetByPNRAsync(string pnr);
    Task<(bool success, string? error)> CancelAsync(string pnr, int userId);
    Task<(bool success, string? error)> DeletePendingAsync(string pnr);
    Task<List<Reservation>> GetAllAsync();
    Task<List<Reservation>> GetByUserIdAsync(int userId);
    Task<int> GetBookedSeatCountAsync(int trainId, DateTime date, string coachType);
}
