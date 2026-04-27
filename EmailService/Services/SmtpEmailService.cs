using System.Net;
using System.Net.Mail;
using EmailService.Models;

namespace EmailService.Services
{
    public class SmtpEmailService
    {
        private readonly IConfiguration _config;

        public SmtpEmailService(IConfiguration config)
        {
            _config = config;
        }

        // SIMPLE EMAIL (NO ATTACHMENT)
        public async Task SendEmailAsync(EmailRequest request)
        {
            var host = _config["SMTP:Host"];
            var port = int.Parse(_config["SMTP:Port"]);
            var username = _config["SMTP:Username"];
            var password = _config["SMTP:Password"];

            using var smtp = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            using var message = new MailMessage(username, request.To, request.Subject, request.Body)
            {
                IsBodyHtml = true
            };

            await smtp.SendMailAsync(message);
        }

        // EMAIL *WITH* PDF ATTACHMENT
        public async Task SendEmailWithAttachmentAsync(string to, string subject, string body, byte[] pdfBytes)
        {
            var host = _config["SMTP:Host"];
            var port = int.Parse(_config["SMTP:Port"]);
            var username = _config["SMTP:Username"];
            var password = _config["SMTP:Password"];

            using var smtp = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            using var message = new MailMessage();
            message.From = new MailAddress(username);
            message.To.Add(to);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            // FIXED: Correct attachment logic
            message.Attachments.Add(new Attachment(new MemoryStream(pdfBytes), "ticket.pdf"));

            await smtp.SendMailAsync(message);
        }
    }
}