using System.ComponentModel.DataAnnotations;

namespace TrainService.DTOs;

public class AddTrainDto
{
    [Required(ErrorMessage = "Train name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Train name must be between 2 and 100 characters.")]
    public string? TrainName { get; set; }

    [Required(ErrorMessage = "Source station is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Source must be between 2 and 100 characters.")]
    public string? Source { get; set; }

    [Required(ErrorMessage = "Destination station is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Destination must be between 2 and 100 characters.")]
    public string? Destination { get; set; }

    [Required(ErrorMessage = "Departure time is required.")]
    public TimeSpan DepartureTime { get; set; }

    [Required(ErrorMessage = "Arrival time is required.")]
    public TimeSpan ArrivalTime { get; set; }

    [RegularExpression(@"^(Daily|((Mon|Tue|Wed|Thu|Fri|Sat|Sun)(,(Mon|Tue|Wed|Thu|Fri|Sat|Sun))*))$",
        ErrorMessage = "RunningDays must be 'Daily' or comma-separated days like 'Mon,Wed,Fri'.")]
    public string? RunningDays { get; set; }

    [Required(ErrorMessage = "Base fare per km is required.")]
    [Range(0.01, 1000, ErrorMessage = "Base fare per km must be between 0.01 and 1000.")]
    public decimal BaseFarePerKm { get; set; }
}

public class TrainDto
{
    [Required(ErrorMessage = "Train name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Train name must be between 2 and 100 characters.")]
    public string? TrainName { get; set; }

    [Required(ErrorMessage = "Source station is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Source must be between 2 and 100 characters.")]
    public string? Source { get; set; }

    [Required(ErrorMessage = "Destination station is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Destination must be between 2 and 100 characters.")]
    public string? Destination { get; set; }

    [Required(ErrorMessage = "Departure time is required.")]
    public TimeSpan DepartureTime { get; set; }

    [Required(ErrorMessage = "Arrival time is required.")]
    public TimeSpan ArrivalTime { get; set; }

    [RegularExpression(@"^(Daily|((Mon|Tue|Wed|Thu|Fri|Sat|Sun)(,(Mon|Tue|Wed|Thu|Fri|Sat|Sun))*))$",
        ErrorMessage = "RunningDays must be 'Daily' or comma-separated days like 'Mon,Wed,Fri'.")]
    public string? RunningDays { get; set; }

    [Required(ErrorMessage = "Base fare per km is required.")]
    [Range(0.01, 1000, ErrorMessage = "Base fare per km must be between 0.01 and 1000.")]
    public decimal BaseFarePerKm { get; set; }
}

public class RouteDto
{
    [Required(ErrorMessage = "Station name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Station name must be between 2 and 100 characters.")]
    public string? StationName { get; set; }

    [Required(ErrorMessage = "Arrival time is required.")]
    public TimeSpan ArrivalTime { get; set; }

    [Required(ErrorMessage = "Departure time is required.")]
    public TimeSpan DepartureTime { get; set; }

    [Required(ErrorMessage = "Stop order is required.")]
    [Range(1, 100, ErrorMessage = "Stop order must be between 1 and 100.")]
    public int StopOrder { get; set; }
}

public class CoachDto
{
    [Required(ErrorMessage = "Coach type is required.")]
    [RegularExpression("^(AC|2A|3A|Sleeper|General|CC|EC)$", ErrorMessage = "Invalid coach type. Must be one of: AC, 2A, 3A, Sleeper, General, CC, EC.")]
    public string? CoachType { get; set; }

    [Required(ErrorMessage = "Seat count is required.")]
    [Range(1, 200, ErrorMessage = "Seat count must be between 1 and 200.")]
    public int SeatCount { get; set; }

    [Required(ErrorMessage = "Price multiplier is required.")]
    [Range(0.1, 10.0, ErrorMessage = "Price multiplier must be between 0.1 and 10.")]
    public decimal PriceMultiplier { get; set; }
}
