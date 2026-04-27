using System.ComponentModel.DataAnnotations;

namespace Shared.DTOs;

public class ReservationDto
{
    [Required(ErrorMessage = "TrainId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "TrainId must be a positive number.")]
    public int TrainId { get; set; }

    [Required(ErrorMessage = "Travel date is required.")]
    [DataType(DataType.Date)]
    public DateTime TravelDate { get; set; }

    [Required(ErrorMessage = "From station is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Station name must be between 2 and 100 characters.")]
    public string? FromStation { get; set; }

    [Required(ErrorMessage = "To station is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Station name must be between 2 and 100 characters.")]
    public string? ToStation { get; set; }

    [Required(ErrorMessage = "Coach type is required.")]
    [RegularExpression("^(AC|2A|3A|Sleeper|General|CC|EC)$", ErrorMessage = "Invalid coach type. Must be one of: AC, 2A, 3A, Sleeper, General, CC, EC.")]
    public string? CoachType { get; set; }

    [Required(ErrorMessage = "At least one passenger is required.")]
    [MinLength(1, ErrorMessage = "At least one passenger is required.")]
    [MaxLength(6, ErrorMessage = "Maximum 6 passengers are allowed.")]
    public List<PassengerDto>? Passengers { get; set; }
}

public class PassengerDto
{
    [Required(ErrorMessage = "Passenger name is required.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Gender is required.")]
    [RegularExpression("^(Male|Female|Other)$", ErrorMessage = "Gender must be Male, Female, or Other.")]
    public string? Gender { get; set; }

    [Required(ErrorMessage = "Age is required.")]
    [Range(1, 125, ErrorMessage = "Age must be between 1 and 125.")]
    public int Age { get; set; }
}