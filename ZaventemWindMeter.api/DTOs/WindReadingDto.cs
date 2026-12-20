namespace ZaventemWindMeter.api.DTOs
{
    public class WindReadingDto
    {
        public DateTime RecordedAt { get; set; }
        public double WindSpeed { get; set; }
        public double WindGust { get; set; }
        public int WindDirectionDegrees { get; set; }
    }
}
