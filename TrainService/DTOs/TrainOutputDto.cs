public class TrainOutputDto
{
    public int TrainId { get; set; }
    public string? TrainName { get; set; }
    public string? Source { get; set; }
    public string? Destination { get; set; }
    public string? RunningDays { get; set; }

    public string? DepartureTime { get; set; }
    public string? ArrivalTime { get; set; }
    public decimal BaseFarePerKm { get; set; }

    public List<RouteOutputDto>? Route { get; set; }
    public List<CoachOutputDto>? Coaches { get; set; }
}

public class RouteOutputDto
{
    public string ?StationName { get; set; }
    public string ?ArrivalTime { get; set; }
    public string ?DepartureTime { get; set; }
}

public class CoachOutputDto
{
    public string ?Type { get; set; }
    public int SeatCount { get; set; }
    public int AvailableSeats { get; set; }
    public decimal PriceMultiplier { get; set; }
}