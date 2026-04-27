using Microsoft.EntityFrameworkCore;
using TrainService.Data;
using TrainService.DTOs;
using TrainService.Models;

namespace TrainService.Repositories;

public class TrainRepository : ITrainRepository
{
    private readonly TrainDbContext _context;
    private readonly BookingClient _bookingClient;

    public TrainRepository(TrainDbContext context, BookingClient bookingClient)
    {
        _context = context;
        _bookingClient = bookingClient;
    }

    public async Task<Train> AddTrainAsync(AddTrainDto dto)
    {
        var train = new Train
        {
            TrainName = dto.TrainName,
            Source = dto.Source,
            Destination = dto.Destination,
            DepartureTime = dto.DepartureTime,
            ArrivalTime = dto.ArrivalTime,
            RunningDays = dto.RunningDays ?? "Daily",
            BaseFarePerKm = dto.BaseFarePerKm
        };
        _context.Trainss.Add(train);
        await _context.SaveChangesAsync();
        return train;
    }

    public async Task<string> AddRoutesAsync(int trainId, List<RouteDto> routesDto)
    {
        var train = await _context.Trainss.FindAsync(trainId);
        if (train == null) return "NOT_FOUND";

        var routes = routesDto.Select(r => new trRoute
        {
            TrainId = trainId,
            StationName = r.StationName,
            ArrivalTime = r.ArrivalTime,
            DepartureTime = r.DepartureTime,
            StopOrder = r.StopOrder
        }).ToList();

        _context.Routes.AddRange(routes);
        await _context.SaveChangesAsync();
        return "OK";
    }

    public async Task<string> AddCoachesAsync(int trainId, List<CoachDto> coachesDto)
    {
        var train = await _context.Trainss.FindAsync(trainId);
        if (train == null) return "NOT_FOUND";

        var coaches = coachesDto.Select(c => new Coach
        {
            TrainId = trainId,
            CoachType = c.CoachType,
            SeatCount = c.SeatCount,
            PriceMultiplier = c.PriceMultiplier
        }).ToList();

        _context.Coaches.AddRange(coaches);
        await _context.SaveChangesAsync();
        return "OK";
    }

    public async Task<List<TrainOutputDto>> GetAllAsync()
    {
        var trains = await _context.Trainss
            .Include(t => t.Routes)
            .Include(t => t.Coaches)
            .ToListAsync();

        return trains.Select(t => MapToOutputDto(t, t.Coaches!.Select(c => new CoachOutputDto
        {
            Type = c.CoachType,
            SeatCount = c.SeatCount,
            AvailableSeats = c.SeatCount,
            PriceMultiplier = c.PriceMultiplier
        }).ToList())).ToList();
    }

    public async Task<Train?> GetByIdAsync(int id) =>
        await _context.Trainss
            .Include(t => t.Routes)
            .Include(t => t.Coaches)
            .FirstOrDefaultAsync(t => t.TrainId == id);

    public async Task<string?> UpdateTrainAsync(int id, TrainDto dto)
    {
        var train = await _context.Trainss.FindAsync(id);
        if (train == null) return null;

        train.TrainName = dto.TrainName;
        train.Source = dto.Source;
        train.Destination = dto.Destination;
        train.RunningDays = dto.RunningDays ?? train.RunningDays;
        train.DepartureTime = dto.DepartureTime;
        train.ArrivalTime = dto.ArrivalTime;
        train.BaseFarePerKm = dto.BaseFarePerKm;

        await _context.SaveChangesAsync();
        return "OK";
    }

    public async Task<string?> UpdateRoutesAsync(int trainId, List<RouteDto> routes)
    {
        var train = await _context.Trainss.Include(t => t.Routes).FirstOrDefaultAsync(t => t.TrainId == trainId);
        if (train == null) return null;

        _context.Routes.RemoveRange(train.Routes!);
        train.Routes = routes.Select(r => new trRoute
        {
            TrainId = trainId,
            StationName = r.StationName,
            ArrivalTime = r.ArrivalTime,
            DepartureTime = r.DepartureTime,
            StopOrder = r.StopOrder
        }).ToList();

        await _context.SaveChangesAsync();
        return "OK";
    }

    public async Task<string?> UpdateCoachesAsync(int trainId, List<CoachDto> coaches)
    {
        var train = await _context.Trainss.Include(t => t.Coaches).FirstOrDefaultAsync(t => t.TrainId == trainId);
        if (train == null) return null;

        _context.Coaches.RemoveRange(train.Coaches!);
        train.Coaches = coaches.Select(c => new Coach
        {
            TrainId = trainId,
            CoachType = c.CoachType,
            SeatCount = c.SeatCount,
            PriceMultiplier = c.PriceMultiplier
        }).ToList();

        await _context.SaveChangesAsync();
        return "OK";
    }

    public async Task<bool> DeleteTrainAsync(int id)
    {
        var train = await _context.Trainss.FindAsync(id);
        if (train == null) return false;

        _context.Trainss.Remove(train);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<TrainOutputDto>> SearchAsync(string source, string destination, DateTime date)
    {
        source = source.Trim().ToLower();
        destination = destination.Trim().ToLower();

        var trains = await _context.Trainss
            .Include(t => t.Routes)
            .Include(t => t.Coaches)
            .ToListAsync();

        var matched = trains.Where(t =>
        {
            var routes = t.Routes!.OrderBy(r => r.StopOrder).ToList();
            var srcIdx = routes.FindIndex(r => r.StationName!.ToLower() == source);
            var dstIdx = routes.FindIndex(r => r.StationName!.ToLower() == destination);
            return srcIdx != -1 && dstIdx != -1 && srcIdx < dstIdx;
        }).ToList();

        return await BuildOutputWithAvailability(matched, date);
    }

    public async Task<List<TrainOutputDto>> GetScheduleAsync(DateTime date, string? station)
    {
        string day = date.DayOfWeek.ToString().Substring(0, 3).ToLower();

        var trains = await _context.Trainss
            .Include(t => t.Routes)
            .Include(t => t.Coaches)
            .Where(t => t.RunningDays == "Daily" || t.RunningDays.ToLower().Contains(day))
            .ToListAsync();

        if (!string.IsNullOrWhiteSpace(station))
        {
            station = station.Trim().ToLower();
            trains = trains.Where(t => t.Routes!.Any(r => r.StationName!.ToLower() == station)).ToList();
        }

        return await BuildOutputWithAvailability(trains, date);
    }

    public async Task<bool?> RunsOnDayAsync(int trainId, DateTime date)
    {
        var train = await _context.Trainss.FindAsync(trainId);
        if (train == null) return null;

        string day = date.DayOfWeek.ToString().Substring(0, 3);
        return train.RunningDays == "Daily" || train.RunningDays.Contains(day);
    }

    public async Task<decimal?> GetFareAsync(int trainId, string fromStation, string toStation, string coachType)
    {
        var train = await _context.Trainss
            .Include(t => t.Routes)
            .Include(t => t.Coaches)
            .FirstOrDefaultAsync(t => t.TrainId == trainId);

        if (train == null) return null;

        var from = train.Routes!.FirstOrDefault(r => r.StationName == fromStation);
        var to = train.Routes!.FirstOrDefault(r => r.StationName == toStation);

        if (from == null || to == null || from.StopOrder >= to.StopOrder) return -1;

        var coach = train.Coaches!.FirstOrDefault(c => c.CoachType == coachType);
        if (coach == null) return -2;

        int distance = to.StopOrder - from.StopOrder;
        decimal coachFare = distance * train.BaseFarePerKm * coach.PriceMultiplier;

        bool isWeekend = DateTime.Now.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        if (isWeekend) coachFare *= 1.10m;

        decimal gst = (coachType.StartsWith("A") || coachType == "3A" || coachType == "2A")
            ? coachFare * 0.05m : 0;

        decimal reservationCharge = coachType switch
        {
            "AC" => 50, "3A" => 40, "Sleeper" => 20, "General" => 15, _ => 20
        };

        return Math.Round(coachFare + gst + reservationCharge, 2);
    }

    private async Task<List<TrainOutputDto>> BuildOutputWithAvailability(List<Train> trains, DateTime date)
    {
        var output = new List<TrainOutputDto>();
        foreach (var t in trains)
        {
            var coachList = new List<CoachOutputDto>();
            foreach (var c in t.Coaches!)
            {
                int booked = await _bookingClient.GetBookedSeats(t.TrainId, date, c.CoachType!);
                coachList.Add(new CoachOutputDto
                {
                    Type = c.CoachType,
                    SeatCount = c.SeatCount,
                    AvailableSeats = Math.Max(c.SeatCount - booked, 0),
                    PriceMultiplier = c.PriceMultiplier
                });
            }
            output.Add(MapToOutputDto(t, coachList));
        }
        return output;
    }

    private static TrainOutputDto MapToOutputDto(Train t, List<CoachOutputDto> coaches) => new()
    {
        TrainId = t.TrainId,
        TrainName = t.TrainName,
        Source = t.Source,
        Destination = t.Destination,
        RunningDays = t.RunningDays,
        DepartureTime = t.DepartureTime.ToString(@"hh\:mm"),
        ArrivalTime = t.ArrivalTime.ToString(@"hh\:mm"),
        BaseFarePerKm = t.BaseFarePerKm,
        Route = t.Routes!.OrderBy(r => r.StopOrder).Select(r => new RouteOutputDto
        {
            StationName = r.StationName,
            ArrivalTime = r.ArrivalTime.ToString(@"hh\:mm"),
            DepartureTime = r.DepartureTime.ToString(@"hh\:mm")
        }).ToList(),
        Coaches = coaches
    };
}
