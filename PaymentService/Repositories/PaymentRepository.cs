using PaymentService.Models;

namespace PaymentService.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private static readonly List<Payment> _payments = new();
    private static int _nextId = 1;

    public Payment ProcessPayment(int reservationId, decimal amount)
    {
        var payment = new Payment
        {
            PaymentId = _nextId++,
            ReservationId = reservationId,
            Amount = amount,
            Status = "Success",
            PaymentDate = DateTime.Now
        };
        _payments.Add(payment);
        return payment;
    }

    public Payment? GetByReservationId(int reservationId) => _payments.FirstOrDefault(p => p.ReservationId == reservationId);

    public IEnumerable<Payment> GetAll() => _payments;
}
