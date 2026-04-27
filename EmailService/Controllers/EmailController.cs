using EmailService.Models;
using EmailService.Services;
using Microsoft.AspNetCore.Mvc;


namespace EmailService.Controllers;

[ApiController]
[Route("api/email")]
public class EmailController : ControllerBase
{
    private readonly SmtpEmailService _emailService;
    private readonly QrCodeService _qr;
    private readonly PdfTicketService _pdf;
    public EmailController(SmtpEmailService emailService,QrCodeService qr, PdfTicketService pdf)
    {
        _emailService = emailService;
        _qr = qr;
        _pdf = pdf;
    }

    [HttpPost("send")]
public async Task<IActionResult> SendTicket([FromBody] TicketEmailDto dto)
        {
            var qrBytes = _qr.GenerateQr(dto.PNR);

            var pdfBytes = _pdf.GeneratePdf(
                dto.PNR,
                dto.TrainName,
                dto.FromStation,
                dto.ToStation,
                dto.TravelDate,
                dto.CoachType,
                dto.Passengers,
                qrBytes
            );

            await _emailService.SendEmailWithAttachmentAsync(
                dto.Email,
                $"Your Ticket - PNR {dto.PNR}",
                "<h2>Your Railway Ticket is Attached</h2>",
                pdfBytes
            );

            return Ok("Ticket email sent successfully.");
        }

    [HttpPost("welcome")]
    public async Task<IActionResult> SendWelcome([FromBody] EmailRequest req)
    {
        await _emailService.SendEmailAsync(req);
        return Ok("Welcome email sent.");
    }
}