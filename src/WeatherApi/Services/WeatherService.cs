using Microsoft.Extensions.Caching.Memory;
using WeatherForecastAggregator.Interfaces;
using WeatherForecastAggregator.Models;

namespace WeatherForecastAggregator.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IEnumerable<IWeatherProvider> _providers;
        private readonly IMemoryCache _memoryCache;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(IEnumerable<IWeatherProvider> providers, IMemoryCache memoryCache, ILogger<WeatherService> logger)
        {
            _providers = providers;
            _memoryCache = memoryCache;
            _logger = logger;
        }

        public async Task<AggregatedWeatherForecasts> GetAggregatedForecastsAsync(string country, string city, DateTime date)
        {
            var forecasts = new List<(string Name, List<WeatherForecast> Forecasts)>();

            var location = $"{city},{country}";

            location = Uri.EscapeDataString(location);

            _logger.LogInformation("Fetching weather forecasts for {Location} on {Date}", location, date.ToString("yyyy-MM-dd"));

            foreach (var provider in _providers)
            {
                var cacheKey = $"{provider.GetType().Name}:{location}:{date:yyyy-MM-dd}";
                var forecast = await _memoryCache.GetOrCreateAsync(cacheKey, async e =>
                {
                    e.SetAbsoluteExpiration(TimeSpan.FromHours(4));
                    e.SetSlidingExpiration(TimeSpan.FromMinutes(30));
                    try
                    {
                        return await provider.GetWeatherAsync(location, date);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error fetching weather data from {Provider} for {Location} on {Date}", provider.GetType().Name, location, date.ToString("yyyy-MM-dd"));
                        return [];
                    }
                });

                forecasts.Add((provider.GetType().Name, forecast));
            }

            return new AggregatedWeatherForecasts
            {
                OpenWeatherForecast = forecasts.FirstOrDefault(x => x.Name.Equals("OpenWeatherProvider")).Forecasts,
                WeatherApiForecast = forecasts.FirstOrDefault(x => x.Name.Equals("WeatherApiProvider")).Forecasts,
                VisualCrossingForecast = forecasts.FirstOrDefault(x => x.Name.Equals("VisualCrossingProvider")).Forecasts
            };
        }
    }
}
