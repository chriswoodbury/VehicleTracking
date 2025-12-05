using VehicleTracking.Models;

namespace VehicleTracking.Services.IService
{
    public interface IIO6Service
    {
        Task<Vehicle> GetVehicleDataAsync(int sn);

        Task<Position> GetPositionDataAsync(int sn);
    }
}
