using EmailService.Services;
using QuestPDF.Infrastructure;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddTransient<SmtpEmailService>();
builder.Services.AddScoped<QrCodeService>();
builder.Services.AddScoped<PdfTicketService>();
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();