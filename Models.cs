using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WeatherApp
{
    public class GeoLocation
    {
        public string Name { get; set; }
        public double Lat { get; set; }
        public double Lon { get; set; }
        public string Country { get; set; }
        public string? State { get; set; }

        [JsonPropertyName("local_names")]
        public Dictionary<string, string>? LocalNames { get; set; }

        public string DisplayName
        {
            get
            {
                string name = LocalNames != null && LocalNames.TryGetValue("pl", out var pl) ? pl : Name;
                return State != null ? $"{name}, {State}, {Country}" : $"{name}, {Country}";
            }
        }

    }
    public class WeatherResponse
    {
        public string Name { get; set; }
        public MainInfo Main { get; set; } = new();
        public List<WeatherInfo> Weather { get; set; } = new();
        public WindInfo Wind { get; set; } = new();
    }
    public class MainInfo
    {
        public double Temp { get; set; }
        [JsonPropertyName("feels_like")]
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public int Pressure { get; set; }
    }
    public class WeatherInfo
    {
        public string Description { get; set; }
        public string Icon { get; set; }
    }
    public class WindInfo
    {
        public double Speed { get; set; }
    }
}
	
