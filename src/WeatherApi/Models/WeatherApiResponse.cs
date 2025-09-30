using System.Text.Json.Serialization;

namespace WeatherForecastAggregator.Models
{
    public class WeatherApiResponse
    {
        public Location? Location { get; set; }
        public Current? Current { get; set; }
        public Forecast? Forecast { get; set; }
    }

    public class Location
    {
        public string? Name { get; set; }
        public string? Country { get; set; }
        public string? Localtime { get; set; }
    }

    public class Current
    {
        [JsonPropertyName("last_updated")]
        public string LastUpdated { get; set; } = string.Empty;
        public double Temp_C { get; set; }
        public double Feelslike_C { get; set; }
        public int Humidity { get; set; }
        public int Wind_Degree { get; set; }
        public double Wind_Kph { get; set; }
        public double Gust_Kph { get; set; }
        public string? Wind_Dir { get; set; }
        public int Cloud { get; set; }
        public Condition? Condition { get; set; }
    }
    public class Forecast
    {
        public List<ForecastDay>? Forecastday { get; set; }
    }

    public class ForecastDay
    {
        public string? Date { get; set; }
        public List<Hour>? Hour { get; set; }
    }

    public class Hour
    {
        [JsonPropertyName("time")]
        public string TimeRaw { get; set; } = string.Empty;
        [JsonIgnore]
        public DateTime Time => DateTime.Parse(TimeRaw);
        public double Temp_C { get; set; }
        public Condition? Condition { get; set; }
        public double Wind_Kph { get; set; }
        public int Wind_Degree { get; set; }
        public int Humidity { get; set; }
        public int Cloud { get; set; }
    }

    public class Condition
    {
        public string? Text { get; set; }
    }
}
