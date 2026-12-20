namespace ZaventemWindMeter.api.DTOs
{
    public class WindReadingDto
    {
        public DateTime RecordedAt { get; set; }
        public double WindSpeedKmh { get; set; }
        public double WindGustKmh { get; set; }
        public int WindDirectionDegrees { get; set; }
    }
}
