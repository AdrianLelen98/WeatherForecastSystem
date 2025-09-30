using WeatherForecastAggregator.Models;

namespace WeatherForecastAggregator.Interfaces
{
    public interface IWeatherProvider
    {
        public Task<List<WeatherForecast>> GetWeatherAsync(string location, DateTime dateTime);
    }
}
