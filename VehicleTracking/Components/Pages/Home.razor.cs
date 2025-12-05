using Microsoft.AspNetCore.Components;
using VehicleTracking.Models;
using VehicleTracking.Services;
using VehicleTracking.Services.IService;

namespace VehicleTracking.Components.Pages
{
    public partial class Home : ComponentBase
    {
        [Inject]
        private IIO6Service? IO6Service { get; set; }

        private int serialNumber = 0;
        private Vehicle? veh;   
        private Position? pos;

        protected override async Task OnInitializedAsync()
        {
            base.OnInitialized();
        }

        protected async Task TrackVehicle()
        {
            if (serialNumber > 0)
            {
                veh = await IO6Service.GetVehicleDataAsync(serialNumber);
                pos = await IO6Service.GetPositionDataAsync(serialNumber);
            }
        }
    }
}
