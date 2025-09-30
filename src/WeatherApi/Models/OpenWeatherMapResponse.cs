using System.Text.Json.Serialization;

namespace WeatherForecastAggregator.Models
{
    public class OpenWeatherMapResponse
    {   
        public List<WeatherEntry> List { get; set; } = [];
        public CityDetails City { get; set; } = new();
    }

    public class WeatherEntry
    {
        [JsonPropertyName("dt_txt")]
        public string DtTxtRaw { get; set; } = string.Empty;

        [JsonIgnore]
        public DateTime DateTime => DateTime.Parse(DtTxtRaw);
        public MainDetails Main { get; set; } = new();
        public List<WeatherDetails> Weather { get; set; } = [];

        public WindDetails Wind { get; set; } = new();

        public CloudsDetails Clouds { get; set; } = new();
    }

    public class MainDetails
    {
        public double Temp { get; set; }
        public double FeelsLike { get; set; }
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public int Pressure { get; set; }
        public int Humidity { get; set; }
    }

    public class WeatherDetails
    {
        public string Main { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class CityDetails
    {
        public string Name { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class WindDetails
    {
        public double Speed { get; set; }
        public int Deg { get; set; }
        public double? Gust { get; set; }
    }

    public class CloudsDetails
    {
        public int All { get; set; }
    }
}
