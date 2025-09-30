namespace WeatherForecastAggregator.Models
{
    public class AggregatedWeatherForecasts
    {
        public List<WeatherForecast>? OpenWeatherForecast { get; set; }
        public List<WeatherForecast>? WeatherApiForecast { get; set; }
        public List<WeatherForecast>? VisualCrossingForecast { get; set; }
    }
}
