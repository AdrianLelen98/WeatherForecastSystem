namespace WeatherForecastAggregator.Models
{
    public class WeatherForecast
    {
        public DateTime? DateTime { get; set; }

        public int TemperatureC { get; set; }

        public string? Summary { get; set; }
        public string? Location { get; internal set; }

        /// <summary>
        /// Wind speed in meters per second (m/s)
        /// </summary>
        public double WindSpeed { get; set; }

        public string? WindDirection { get; set; }

        public double Humidity { get; set; }

        public string? Clouds { get; set; }
    }
}
