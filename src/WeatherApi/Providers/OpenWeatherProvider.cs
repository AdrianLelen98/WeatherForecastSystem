using Microsoft.Extensions.Options;
using WeatherForecastAggregator.Configuration;
using WeatherForecastAggregator.Interfaces;
using WeatherForecastAggregator.Mappers;
using WeatherForecastAggregator.Models;

namespace WeatherForecastAggregator.Providers
{
    public class OpenWeatherProvider : IWeatherProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public OpenWeatherProvider(IHttpClientFactory httpClientFactory, IOptions<WeatherForecastAggregatorSettings> options)
        {
            var settings = options.Value;

            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(settings.OpenWeatherMapBaseUrl);
            _apiKey = settings.OpenWeatherMapKey;
        }
        public async Task<List<WeatherForecast>> GetWeatherAsync(string location, DateTime dateTime)
        {
            var query = $"forecast?q={location}&appid={_apiKey}&units=metric";

            using var response = await _httpClient.GetAsync(query, HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
            {
                return [];
            }

            var content = await response.Content.ReadFromJsonAsync<OpenWeatherMapResponse>();

            if (content?.List is null || content.List.Count == 0)
                return [];

            var targetDay = dateTime.Date;
            var itemsForDay = content.List
                .Where(e => e.DateTime.Date == targetDay)
                .OrderBy(e => e.DateTime)
                .ToList();

            var dailyForecast = new List<WeatherForecast>(itemsForDay.Count);
            foreach (var item in itemsForDay)
            {
                var forecast = item.Weather.FirstOrDefault();

                dailyForecast.Add(new WeatherForecast
                {
                    DateTime = item.DateTime,
                    TemperatureC = (int)Math.Round(item.Main.Temp),
                    Summary = forecast is null ? "N/A" : $"{forecast.Main} - {forecast.Description}",
                    Location = $"{content.City?.Name}, {content.City?.Country}",
                    WindSpeed = Math.Round(item.Wind.Speed, 2),
                    WindDirection = WindDirectionMapper.ToDescription(item.Wind.Deg),
                    Humidity = item.Main.Humidity,
                    Clouds = CloudCoverageMapper.ToDescription(item.Clouds.All)
                });
            }

            return dailyForecast;
        }
    }
}
