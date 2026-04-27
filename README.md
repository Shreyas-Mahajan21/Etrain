# RailRes - Railway Reservation System

A microservices-based railway reservation system built with ASP.NET Core (.NET 10).

## Architecture

```
                        ┌─────────────────┐
                        │   API Gateway   │
                        │  (Ocelot) :5015 │
                        └────────┬────────┘
                                 │
          ┌──────────────────────┼──────────────────────┐
          │                      │                      │
          ▼                      ▼                      ▼
  ┌───────────────┐    ┌──────────────────┐   ┌─────────────────┐
  │  UserService  │    │  TrainService    │   │ BookingService  │
  │    :5105      │    │     :5268        │   │     :5040       │
  └───────────────┘    └──────────────────┘   └────────┬────────┘
                                                        │
                                          ┌─────────────┴──────────────┐
                                          │                            │
                                          ▼                            ▼
                                 ┌─────────────────┐       ┌──────────────────┐
                                 │ PaymentService  │       │  EmailService    │
                                 │     :5029       │       │     :5016        │
                                 └─────────────────┘       └──────────────────┘
```

## Services

| Service | Port | Database | Description |
|---|---|---|---|
| ApiGateway | 5015 | - | Ocelot reverse proxy, JWT validation |
| UserService | 5105 | UserService (SQL Server) | Auth, JWT token generation |
| TrainService | 5268 | TrainService (SQL Server) | Train, route, coach management |
| BookingService | 5040 | BookingDb (SQL Server) | Reservations, seat assignment |
| PaymentService | 5029 | In-Memory | Payment processing |
| EmailService | 5016 | - | PDF ticket generation, QR code, SMTP email |

## Tech Stack

- **Framework**: ASP.NET Core (.NET 10)
- **Database**: SQL Server with Entity Framework Core
- **Auth**: JWT Bearer tokens
- **Gateway**: Ocelot
- **Email**: MailKit + SMTP (Gmail)
- **PDF**: QuestPDF
- **QR Code**: QRCoder
- **Logging**: Serilog (console + file) — UserService
- **Testing**: xUnit, Moq, EF Core InMemory, Coverlet

## Prerequisites

- .NET 10 SDK
- SQL Server
- Gmail account with App Password (for email)

## Getting Started

### 1. Configure Databases

Update the connection strings in `appsettings.json` for each service:

- `UserService/appsettings.json`
- `TrainService/appsettings.json`
- `BookingService/appsettings.json`

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=<your-server>;Database=<DbName>;TrustServerCertificate=True;User ID=<user>;Password=<password>"
}
```

### 2. Run Migrations

```bash
cd UserService
dotnet ef database update

cd ../TrainService
dotnet ef database update

cd ../BookingService
dotnet ef database update
```

### 3. Configure Email (EmailService)

Update `EmailService/appsettings.json`:

```json
"SMTP": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "Username": "<your-gmail>",
  "Password": "<your-app-password>"
}
```

### 4. Run All Services

Open a separate terminal for each service and run:

```bash
cd ApiGateway && dotnet run
cd UserService && dotnet run
cd TrainService && dotnet run
cd BookingService && dotnet run
cd PaymentService && dotnet run
cd EmailService && dotnet run
```

## API Endpoints

All requests go through the API Gateway at `http://localhost:5015`.

### Auth (UserService)
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/auth/register` | None | Register as Passenger |
| POST | `/auth/login` | None | Login, returns JWT token |
| POST | `/auth/registerAdmin` | Admin | Register an Admin user |
| GET | `/auth/me` | Any | Get current user info |

### Train (TrainService)
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/train/add` | Admin | Add a new train |
| POST | `/train/{id}/routes` | Admin | Add routes to a train |
| POST | `/train/{id}/coaches` | Admin | Add coaches to a train |
| GET | `/train` | Admin | Get all trains |
| GET | `/train/{id}` | None | Get train by ID |
| GET | `/train/search` | None | Search trains by source, destination, date |
| GET | `/train/schedule` | None | Get schedule by date and station |
| GET | `/train/fare` | None | Calculate fare |
| GET | `/train/runs` | None | Check if train runs on a date |
| PUT | `/train/{id}` | Admin | Update train |
| PUT | `/train/{id}/routes` | Admin | Update routes |
| PUT | `/train/{id}/coaches` | Admin | Update coaches |
| DELETE | `/train/{id}` | Admin | Delete train |

### Reservation (BookingService)
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/reservation` | Passenger | Book a ticket |
| GET | `/reservation/{pnr}` | Any | Get reservation by PNR |
| POST | `/reservation/cancel/{pnr}` | Passenger | Cancel a ticket |
| GET | `/reservation/my` | Passenger | Get my reservations |
| GET | `/reservation` | Admin | Get all reservations |
| GET | `/reservation/availability` | None | Check seat availability |

### Payment (PaymentService)
| Method | Endpoint | Auth | Description |
|---|---|---|---|
| POST | `/payment` | Passenger | Process payment |
| GET | `/payment` | Admin | Get all payments |

## Authentication

1. Register via `POST /auth/register`
2. Login via `POST /auth/login` to get a JWT token
3. Add the token to all protected requests:
   ```
   Authorization: Bearer <your-token>
   ```

Tokens expire after **2 hours**.

## Roles

- **Passenger** — can book, cancel, view own reservations
- **Admin** — can manage trains, view all reservations and payments, register admins

## Booking Flow

```
1. Search train        → GET /train/search
2. Check fare          → GET /train/fare
3. Book ticket         → POST /reservation  (triggers payment + email)
4. Payment processed   → PaymentService
5. PDF ticket emailed  → EmailService (QR code + PDF attachment)
```

## Coach Types

| Code | Type | Berths |
|---|---|---|
| AC | AC First Class | Lower, Middle, Upper |
| 2A | AC 2 Tier | Lower, Middle, Upper |
| 3A | AC 3 Tier | Lower, Middle, Upper |
| Sleeper | Sleeper | Lower, Middle, Upper |
| General | General | None |
| CC | Chair Car | None |
| EC | Executive Chair Car | None |

## Project Structure

```
RailRes/
├── ApiGateway/           # Ocelot gateway
├── UserService/          # Auth + JWT
├── TrainService/         # Train management
├── BookingService/       # Reservations
├── PaymentService/       # Payments
├── EmailService/         # Email + PDF + QR
├── Shared/               # Shared DTOs
├── UserService.Tests/    # xUnit tests for UserService
└── RailwayReservationSystem.slnx
```

## Running Tests

```bash
cd UserService.Tests
dotnet test --collect:"XPlat Code Coverage"
```

Tests cover `AuthController` and `JwtService` with 11 test cases using an in-memory database.
