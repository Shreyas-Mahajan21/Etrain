// namespace BookingService.Services
// {
//     public class TrainClient
//     {
//         private readonly HttpClient _client;

//         public TrainClient(HttpClient client)
//         {
//             _client = client;
//         }

//         public async Task<bool> TrainExists(int trainId)
//         {
//             try
//             {
//                 var res = await _client.GetAsync($"/api/train/{trainId}");
//                 return res.IsSuccessStatusCode;
//             }
//             catch(Exception)
//             {
//                 // Train service unreachable
//                 return false;
//             }
//         }
//         // public async Task<decimal> GetFare(int trainId)
//         // {
//         //     var res = await _client.GetFromJsonAsync<TrainFareResponse>($"/api/train/fare/{trainId}");
//         //     return res.Fare;
//         // }

//         // public class TrainFareResponse {
//         //     public decimal Fare { get; set; }
//         // }

        
// public async Task<bool> RunsOnDate(int trainId, DateTime date)
// {
//     var res = await _client.GetAsync($"/api/train/runs?trainId={trainId}&date={date}");
//     return res.IsSuccessStatusCode;
// }


// // public async Task<decimal> CalculateFare(int trainId, string from, string to, string coach)
// // {
// //     var response = await _client.GetFromJsonAsync<FareResponse>(
// //         $"/api/train/fare?trainId={trainId}&fromStation={from}&toStation={to}&coachType={coach}");

// //     return response.Fare;
// // }

// // public class FareResponse
// //     {
// //         public decimal Fare { get; set; }
// //     }

    
// public async Task<decimal> GetFare(int trainId, string fromStation, string toStation, string coachType)
//         {
//             string url = $"/api/train/fare?trainId={trainId}&fromStation={fromStation}&toStation={toStation}&coachType={coachType}";

//             var response = await _client.GetFromJsonAsync<FareResponse>(url);

//             if (response == null)
//                 throw new Exception("Fare calculation failed. TrainService returned null.");

//             return response.Fare;
//         }

//     public class FareResponse
//     {
//         public decimal Fare { get; set; }
//     }


//     }
// }

using System.Net.Http.Json;

namespace BookingService.Services
{
    public class TrainClient
    {
        private readonly HttpClient _client;

        public TrainClient(HttpClient client)
        {
            _client = client;
        }

        // Check if train exists
        public async Task<bool> TrainExists(int trainId)
        {
            try
            {
                var res = await _client.GetAsync($"/api/train/{trainId}");
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Check if train runs on a specific date
        public async Task<bool> RunsOnDate(int trainId, DateTime date)
        {
            try
            {
                var res = await _client.GetAsync(
                    $"/api/train/runs?trainId={trainId}&date={date:yyyy-MM-dd}"
                );

                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Calculate fare based on stations + coach type    
        public async Task<decimal> GetFare(int trainId, string fromStation, string toStation, string coachType)
        {
            string url = $"/api/train/fare?trainId={trainId}&fromStation={fromStation}&toStation={toStation}&coachType={coachType}";

            var response = await _client.GetFromJsonAsync<FareResponse>(url);

            if (response == null)
                throw new Exception("Fare calculation failed. TrainService returned null.");

            return response.Fare;
        }

        public async Task<TrainDetailResponse> GetTrainDetails(int trainId)
{
    return await _client.GetFromJsonAsync<TrainDetailResponse>($"/api/train/{trainId}");
}
    }

    public class FareResponse
    {
        public decimal Fare { get; set; }
    }

    public class TrainDetailResponse
{
    public string TrainName{get;set;}
    public List<CoachDetail> Coaches { get; set; }
}

public class CoachDetail
{
    public string CoachType { get; set; }
    public int SeatCount { get; set; }
}
}