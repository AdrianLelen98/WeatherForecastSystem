namespace WeatherForecastAggregator.Configuration
{
    public class WeatherForecastAggregatorSettings
    {
        public required string OpenWeatherMapKey { get; set; }
        public required string OpenWeatherMapBaseUrl { get; set; }
        public required string WeatherApiKey { get; set; }
        public required string WeatherApiBaseUrl { get; set; }
        public required string VisualCrossingKey { get; set; }
        public required string VisualCrossingBaseUrl { get; set; }
    }
}
