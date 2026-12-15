namespace ZaventemWindMeter.api.Models
{
    public class WindReading
    {
        public int Id { get; set; }
        public DateTime RecordedAt { get; set; }
        public double WindSpeedKmh { get; set; }

        public double WindGustKmh {  get; set; }

        public int WindDirectionDegrees { get; set; }
    }
}
