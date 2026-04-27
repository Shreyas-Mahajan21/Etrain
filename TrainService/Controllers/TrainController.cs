namespace TrainService.Controllers;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrainService.DTOs;
using TrainService.Repositories;

[ApiController]
[Route("api/train")]
public class TrainController : ControllerBase
{
    private readonly ITrainRepository _repo;

    public TrainController(ITrainRepository repo) => _repo = repo;

    [Authorize(Roles = "Admin")]
    [HttpPost("add")]
    public async Task<IActionResult> AddTrain([FromBody] AddTrainDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var train = await _repo.AddTrainAsync(dto);
        return Ok(new { message = "Train added successfully", trainId = train.TrainId });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{trainId}/routes")]
    public async Task<IActionResult> AddRoutes(int trainId, [FromBody] List<RouteDto> routesDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _repo.AddRoutesAsync(trainId, routesDto);
        return result == "NOT_FOUND" ? NotFound("Train not found.") : Ok("Routes added successfully.");
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{trainId}/coaches")]
    public async Task<IActionResult> AddCoaches(int trainId, [FromBody] List<CoachDto> coachesDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _repo.AddCoachesAsync(trainId, coachesDto);
        return result == "NOT_FOUND" ? NotFound("Train not found.") : Ok("Coaches added successfully.");
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repo.GetAllAsync());

    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var train = await _repo.GetByIdAsync(id);
        return train == null ? NotFound() : Ok(train);
    }

    [AllowAnonymous]
    [HttpGet("search")]
    public async Task<IActionResult> Search(string source, string destination, DateTime date)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination))
                return BadRequest("Source and destination are required.");
            if (date == default) return BadRequest("Date is required.");
            if (date.Date < DateTime.Today) return BadRequest("Cannot search trains for past dates.");

            var results = await _repo.SearchAsync(source, destination, date);
            return Ok(results);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Search error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            return StatusCode(500, new { message = "An error occurred while searching trains.", error = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpGet("schedule")]
    public async Task<IActionResult> GetSchedule(DateTime date, string? station)
    {
        if (date == default) return BadRequest("Date is required.");
        return Ok(await _repo.GetScheduleAsync(date, station));
    }

    [HttpGet("runs")]
    public async Task<IActionResult> RunsOnDay(int trainId, DateTime date)
    {
        var result = await _repo.RunsOnDayAsync(trainId, date);
        if (result == null) return NotFound();
        return result.Value ? Ok(true) : BadRequest("Train does not run on this date");
    }

    [HttpGet("fare")]
    public async Task<IActionResult> GetFare(int trainId, string fromStation, string toStation, string coachType)
    {
        var fare = await _repo.GetFareAsync(trainId, fromStation, toStation, coachType);
        if (fare == null) return NotFound();
        if (fare == -1) return BadRequest("Invalid route selection.");
        if (fare == -2) return BadRequest("Invalid coach type.");
        return Ok(new { fare });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTrain(int id, [FromBody] TrainDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _repo.UpdateTrainAsync(id, dto);
        return result == null ? NotFound("Train not found") : Ok("Train updated.");
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{trainId}/routes")]
    public async Task<IActionResult> UpdateRoutes(int trainId, [FromBody] List<RouteDto> routes)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _repo.UpdateRoutesAsync(trainId, routes);
        return result == null ? NotFound("Train not found") : Ok("Routes updated.");
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{trainId}/coaches")]
    public async Task<IActionResult> UpdateCoaches(int trainId, [FromBody] List<CoachDto> coaches)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var result = await _repo.UpdateCoachesAsync(trainId, coaches);
        return result == null ? NotFound("Train not found.") : Ok("Coaches updated.");
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrain(int id)
    {
        var deleted = await _repo.DeleteTrainAsync(id);
        return deleted ? Ok("Deleted") : NotFound();
    }
}
