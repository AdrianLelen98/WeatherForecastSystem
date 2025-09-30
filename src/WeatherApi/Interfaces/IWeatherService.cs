using WeatherForecastAggregator.Models;

namespace WeatherForecastAggregator.Interfaces
{
    public interface IWeatherService
    {
        Task<AggregatedWeatherForecasts> GetAggregatedForecastsAsync(string country, string city, DateTime date);
    }
}
