using Microsoft.Extensions.Options;
using System.Diagnostics.Metrics;
using WeatherForecastAggregator.Configuration;
using WeatherForecastAggregator.Interfaces;
using WeatherForecastAggregator.Mappers;
using WeatherForecastAggregator.Models;

namespace WeatherForecastAggregator.Providers
{
    public class WeatherApiProvider : IWeatherProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public WeatherApiProvider(IHttpClientFactory httpClientFactory, IOptions<WeatherForecastAggregatorSettings> options)
        {
            var settings = options.Value;

            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(settings.WeatherApiBaseUrl);
            _apiKey = settings.WeatherApiKey;
        }

        public async Task<List<WeatherForecast>> GetWeatherAsync(string location, DateTime dateTime)
        {
            var query = $"forecast.json?key={_apiKey}&q={location}&days=3&aqi=no&alerts=no";

            using var response = await _httpClient.GetAsync(query, HttpCompletionOption.ResponseHeadersRead);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Error fetching weather data: {response.ReasonPhrase}");
            }

            var mappedResponse = await response.Content.ReadFromJsonAsync<WeatherApiResponse>();

            if (mappedResponse?.Forecast?.Forecastday is null || mappedResponse.Forecast.Forecastday.Count == 0)
                return [];

            var target = dateTime.ToString("yyyy-MM-dd");
            var day = mappedResponse.Forecast.Forecastday.FirstOrDefault(d => d.Date == target)
                      ?? mappedResponse.Forecast.Forecastday.FirstOrDefault();

            if (day?.Hour is null || day.Hour.Count == 0)
                return [];

            var dailyForecast = day.Hour
                .OrderBy(h => h.Time)
                .Select(h => new WeatherForecast
                {
                    DateTime = h.Time,
                    TemperatureC = (int)Math.Round(h.Temp_C),
                    Summary = h.Condition?.Text ?? "N/A",
                    Location = $"{mappedResponse.Location?.Name}, {mappedResponse.Location?.Country}",
                    WindSpeed = Math.Round(h.Wind_Kph / 3.6, 2),
                    WindDirection = WindDirectionMapper.ToDescription(h.Wind_Degree),
                    Humidity = h.Humidity,
                    Clouds = CloudCoverageMapper.ToDescription(h.Cloud)
                })
                .ToList();


            return dailyForecast;
        }
    }
}
