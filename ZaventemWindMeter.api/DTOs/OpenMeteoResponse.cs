using System.Text.Json.Serialization;

namespace ZaventemWindMeter.api.DTOs
{
    public class OpenMeteoResponse
    {
        [JsonPropertyName("current")]
        public CurrentWindData? Current {  get; set; }

        [JsonPropertyName("hourly")]
        public HourlyWindData? Hourly { get; set; }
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

    public class HourlyWindData
    {
        [JsonPropertyName("time")]
        public List<string> Time { get; set; } = [];

        [JsonPropertyName("wind_speed_10m")]
        public List<double?> WindSpeed10m { get; set; } = [];

        [JsonPropertyName("wind_gusts_10m")]
        public List<double?> WindGusts10m { get; set; } = [];

        [JsonPropertyName("wind_direction_10m")]
        public List<int?> WindDirection10m { get; set; } = [];
    }
}
