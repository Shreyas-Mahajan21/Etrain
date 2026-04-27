using TrainService.DTOs;
using TrainService.Models;

namespace TrainService.Repositories;

public interface ITrainRepository
{
    Task<Train> AddTrainAsync(AddTrainDto dto);
    Task<string> AddRoutesAsync(int trainId, List<RouteDto> routesDto);
    Task<string> AddCoachesAsync(int trainId, List<CoachDto> coachesDto);
    Task<List<TrainOutputDto>> GetAllAsync();
    Task<Train?> GetByIdAsync(int id);
    Task<string?> UpdateTrainAsync(int id, TrainDto dto);
    Task<string?> UpdateRoutesAsync(int trainId, List<RouteDto> routes);
    Task<string?> UpdateCoachesAsync(int trainId, List<CoachDto> coaches);
    Task<bool> DeleteTrainAsync(int id);
    Task<List<TrainOutputDto>> SearchAsync(string source, string destination, DateTime date);
    Task<List<TrainOutputDto>> GetScheduleAsync(DateTime date, string? station);
    Task<bool?> RunsOnDayAsync(int trainId, DateTime date);
    Task<decimal?> GetFareAsync(int trainId, string fromStation, string toStation, string coachType);
}
