using Microsoft.Extensions.Options;
using System.Globalization;
using System.Text.Json;
using WeatherForecastAggregator.Configuration;
using WeatherForecastAggregator.Interfaces;
using WeatherForecastAggregator.Mappers;
using WeatherForecastAggregator.Models;

namespace WeatherForecastAggregator.Providers
{
    public class VisualCrossingProvider : IWeatherProvider
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public VisualCrossingProvider(IHttpClientFactory httpClientFactory, IOptions<WeatherForecastAggregatorSettings> options)
        {
            var settings = options.Value;

            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(settings.VisualCrossingBaseUrl);
            _apiKey = settings.VisualCrossingKey;
        }

        public async Task<List<WeatherForecast>> GetWeatherAsync(string location, DateTime date)
        {
            var query = $"{location}/{date:yyyy-MM-dd}?unitGroup=metric&key={_apiKey}&include=hours";

            using var response = await _httpClient.GetAsync(query, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode)
                return [];

            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var mappedResponse = await response.Content.ReadFromJsonAsync<VisualCrossingResponse>(jsonOptions);

            var day = mappedResponse?.Days?.FirstOrDefault();
            if (day?.Hours is null || day.Hours.Count == 0)
                return [];

            var dayDate = DateOnly.Parse(day.Datetime, CultureInfo.InvariantCulture);

            var dailyForecast = new List<WeatherForecast>(day.Hours.Count);
            foreach (var h in day.Hours.OrderBy(h => h.Datetime))
            {
                if (!TimeOnly.TryParseExact(h.Datetime, ["HH:mm:ss", "HH:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var time))
                {
                    time = new TimeOnly(12, 0);
                }

                var dateTime = dayDate.ToDateTime(time);

                dailyForecast.Add(new WeatherForecast
                {
                    DateTime = dateTime,
                    TemperatureC = (int)Math.Round(h.Temp ?? 0),
                    Summary = h.Conditions ?? "N/A",
                    Location = mappedResponse?.ResolvedAddress,
                    WindSpeed = Math.Round((h.Windspeed ?? 0) / 3.6, 2),
                    WindDirection = WindDirectionMapper.ToDescription(h.Winddir ?? 0),
                    Humidity = (int)Math.Round(h.Humidity ?? 0),
                    Clouds = CloudCoverageMapper.ToDescription(Math.Round(h.Cloudcover ?? 0))
                });
            }

            return dailyForecast;
        }
    }
}
