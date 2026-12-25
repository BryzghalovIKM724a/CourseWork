namespace CourseWork.Core.DTOs
{
    public class NoiseMeasurementDto
    {
        public int Id { get; set; }
        public double LevelDb { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime MeasuredAt { get; set; }
        public int DeviceId { get; set; }
        public string DeviceName { get; set; } = string.Empty;
    }
}