using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using EmailService.Models;
using QuestPDF.Helpers;
namespace EmailService.Services
{
    public class PdfTicketService
    {
        public byte[] GeneratePdf(
            string pnr,
            string trainName,
            string from,
            string to,
            DateTime date,
            string coachType,
            List<PassengerTicketDto> passengers,
            byte[] qrBytes)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);

                    page.Header().Text($"PNR: {pnr} - Railway E-Ticket")
                        .FontSize(24).Bold();

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Train: {trainName}");
                        col.Item().Text($"From: {from}  →  To: {to}");
                        col.Item().Text($"Travel Date: {date:yyyy-MM-dd}");
                        col.Item().Text($"Coach Type: {coachType}");

                        col.Item().PaddingVertical(10).Text("Passengers:").FontSize(16).Bold();

                        foreach (var p in passengers)
                        {
                            col.Item().Text($"{p.Name} - Seat {p.SeatNumber} ({p.Berth})");
                        }

                        col.Item().PaddingVertical(10).Text("Scan QR for Verification:");

                        col.Item().Image(qrBytes);
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}