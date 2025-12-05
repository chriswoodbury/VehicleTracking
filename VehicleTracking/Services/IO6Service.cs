using System;
using System.Text.Json;
using VehicleTracking.Models;
using VehicleTracking.Services.IService;

namespace VehicleTracking.Services
{
    public class IO6Service : IIO6Service
    {
        private readonly HttpClient _httpClient;

        public IO6Service(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Vehicle> GetVehicleDataAsync(int sn)
        {
            try
            {
                var data = await _httpClient.GetFromJsonAsync<Vehicle>($"https://localhost:7286/api/vehicle/{sn}");
                return data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public async Task<Position> GetPositionDataAsync(int sn)
        {
            try
            {
                var data = await _httpClient.GetFromJsonAsync<Position>($"https://localhost:7286/api/position/{sn}");
                return data;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
