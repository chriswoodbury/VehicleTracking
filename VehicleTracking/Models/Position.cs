namespace VehicleTracking.Models
{
    public class Position
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int Time { get; set; }
        public int Serial { get; set; }
        public int Latitude { get; set; }
        public int Longitude { get; set; }
        public int pdop { get; set; }
        public int speed { get; set; }
        public int course { get; set; }
        public int altitude { get; set; }
        public int fixmode { get; set; }
        public int satellites { get; set; }
        public string? PositionType { get; set; }
        public int distance { get; set; }
    }
}
