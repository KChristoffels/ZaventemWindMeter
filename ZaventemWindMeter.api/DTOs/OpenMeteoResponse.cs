using System.Text.Json.Serialization;

namespace ZaventemWindMeter.api.DTOs
{
    public class OpenMeteoResponse
    {
        [JsonPropertyName("current")]
        public CurrentWindData? Current {  get; set; }
    }

    public class CurrentWindData 
    {
        [JsonPropertyName("time")]
        public string Time { get; set; } = string.Empty;

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed10m { get; set; }

        [JsonPropertyName("wind_gusts_10m")]
        public double WindGusts10m { get; set; }

        [JsonPropertyName("wind_direction_10m")]

        public int WindDirection10m { get; set; }

    }
}
