namespace CourseWork.Core.Entities
{
    public class NoiseMeasurement
    {
        public int Id { get; set; }
        public double LevelDb { get; set; }
        public string Category { get; set; } = string.Empty;
        public DateTime MeasuredAt { get; set; }

        public int DeviceId { get; set; }
        public Device? Device { get; set; }
    }
}