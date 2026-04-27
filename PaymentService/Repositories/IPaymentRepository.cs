using PaymentService.Models;

namespace PaymentService.Repositories;

public interface IPaymentRepository
{
    Payment ProcessPayment(int reservationId, decimal amount);
    Payment? GetByReservationId(int reservationId);
    IEnumerable<Payment> GetAll();
}
