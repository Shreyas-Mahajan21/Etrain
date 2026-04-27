using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using BookingService.Data;
using BookingService.Services;
using BookingService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ✅ DATABASE
builder.Services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlServer("Server=.;Database=BookingDb;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddHttpContextAccessor();
// ✅ HTTP CLIENT (Train Service)
builder.Services.AddHttpClient<TrainClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5268/"); 
});
builder.Services.AddHttpClient<EmailClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5016/");
});
builder.Services.AddHttpClient<PaymentClient>(c =>
{
    c.BaseAddress = new Uri("http://localhost:5029/");
});
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
// ✅ CONTROLLERS
builder.Services.AddControllers();

// ✅ JWT AUTH
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "RailRes",
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("THIS_IS_SECRET_KEY_MORE_ADDITION_TO_THIS_12345"))
    };
});

// ✅ AUTHORIZATION
builder.Services.AddAuthorization();

// ✅ BASIC SWAGGER (NO OpenApi.Models)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ✅ MIDDLEWARE
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();