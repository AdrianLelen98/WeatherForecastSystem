using Bogus;
using FluentAssertions;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using NSubstitute;
using System.Globalization;
using System.Net;
using System.Text;
using WeatherForecastAggregator.Interfaces;
using WeatherForecastAggregator.Models;
using WeatherForecastAggregator.Providers;
using WeatherForecastAggregator.Services;
using Xunit;

namespace WeatherForecastAggregator.Tests.ServicesTests
{
    public class WeatherServiceCacheTests
    {
        private static List<WeatherForecast> mockOpenWeather;
        private static List<WeatherForecast> mockWeatherApi;
        private static List<WeatherForecast> mockVisualCrossing;

        private static WeatherService SetupDependencies(out IMemoryCache cache)
        {
            Randomizer.Seed = new Random(12345);
            var faker = new Faker<WeatherForecast>()
                .RuleFor(x => x.DateTime, f => DateTime.UtcNow.Date.AddHours(f.Random.Int(0, 23)))
                .RuleFor(x => x.TemperatureC, f => f.Random.Int(-10, 30))
                .RuleFor(x => x.Summary, f => f.PickRandom("Clear", "Clouds", "Rain"))
                .RuleFor(x => x.Location, "Warsaw, PL")
                .RuleFor(x => x.WindSpeed, f => f.Random.Double(0, 15))
                .RuleFor(x => x.WindDirection, f => f.PickRandom("N", "E", "S", "W"))
                .RuleFor(x => x.Humidity, f => f.Random.Int(30, 90))
                .RuleFor(x => x.Clouds, f => f.PickRandom("Clear", "Overcast"));

            mockOpenWeather = faker.Generate(3);
            mockWeatherApi = faker.Generate(4);
            mockVisualCrossing = faker.Generate(5);

            string ToTime(int i) => $"{i:00}:00:00";
            int Deg(string d) => d switch { "N" => 0, "E" => 90, "S" => 180, "W" => 270, _ => 0 };
            double Cloud(string c) => c == "Clear" ? 0.0 : 100.0;
            var day = DateTime.UtcNow.Date;

            var options = Substitute.For<IOptions<Configuration.WeatherForecastAggregatorSettings>>();
            options.Value.Returns(new Configuration.WeatherForecastAggregatorSettings
            {
                OpenWeatherMapBaseUrl = "http://owm.test/",
                OpenWeatherMapKey = "key",
                VisualCrossingBaseUrl = "http://vc.test/",
                VisualCrossingKey = "key",
                WeatherApiBaseUrl = "http://wa.test/",
                WeatherApiKey = "key"
            });

            // ========= VisualCrossing =========
            var visualCrossingHours = mockVisualCrossing.Select((f, i) => new
            {
                datetime = ToTime(i),
                temp = (double)f.TemperatureC,
                windspeed = f.WindSpeed,
                winddir = Deg(f.WindDirection ?? "N"),
                humidity = (double)f.Humidity,
                cloudcover = Cloud(f.Clouds ?? "Clear"),
                conditions = f.Summary ?? "N/A"
            });

            var visualCrossingJson = $$"""
                {
                   "resolvedAddress": "Warsaw, PL",
                   "days": [
                   { "datetime": "{{day:yyyy-MM-dd}}", "hours": {{System.Text.Json.JsonSerializer.Serialize(visualCrossingHours)}} }
                   ]
                }    
                """;

            var visualCrossingHandler = HttpMessageHandlerReturn(visualCrossingJson);
            var visualCrossingHttpClient = new HttpClient(visualCrossingHandler.Object) { BaseAddress = new Uri("http://vc.local/") };

            var visualCrossingHttpFactory = Substitute.For<IHttpClientFactory>();

            visualCrossingHttpFactory.CreateClient().Returns(visualCrossingHttpClient);
            visualCrossingHttpFactory.CreateClient(Arg.Any<string>()).Returns(visualCrossingHttpClient);

            var visualCrossing = new VisualCrossingProvider(visualCrossingHttpFactory, options);

            // ========= OpenWeather =========
            var openWeatherList = mockOpenWeather.Select(f => new
            {
                dt = ((DateTimeOffset)f.DateTime!.Value).ToUnixTimeSeconds(),
                dt_txt = f.DateTime!.Value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                main = new { temp = f.TemperatureC + 273.15, humidity = f.Humidity },
                wind = new { speed = f.WindSpeed, deg = Deg(f.WindDirection ?? "N") },
                clouds = new { all = Cloud(f.Clouds ?? "Clear") },
                weather = new[] { new { description = f.Summary ?? "N/A" } }
            });
            var openWeatherJson = $$"""{ "list": {{System.Text.Json.JsonSerializer.Serialize(openWeatherList)}} }""";
            var openWeatherHandler = HttpMessageHandlerReturn(openWeatherJson);
            var openWeatherHttpClient = new HttpClient(openWeatherHandler.Object) { BaseAddress = new Uri("http://openWeather.local/") };

            var openWeatherHttpFactory = Substitute.For<IHttpClientFactory>();
            openWeatherHttpFactory.CreateClient().Returns(openWeatherHttpClient);
            openWeatherHttpFactory.CreateClient(Arg.Any<string>()).Returns(openWeatherHttpClient);

            var openWeather = new OpenWeatherProvider(openWeatherHttpFactory, options);

            // ========= WeatherApi =========
            var weatherApiHours = mockWeatherApi.Select((f, i) => new
            {
                time_epoch = ((DateTimeOffset)f.DateTime!.Value).ToUnixTimeSeconds(),
                time = $"{day:yyyy-MM-dd} {ToTime(i)[..5]}",
                temp_c = f.TemperatureC,
                humidity = f.Humidity,
                wind_kph = Math.Round(f.WindSpeed * 3.6, 2),
                wind_degree = Deg(f.WindDirection ?? "N"),
                cloud = Cloud(f.Clouds ?? "Clear"),
                condition = new { text = f.Summary ?? "N/A" }
            });
            var weatherApiJson = $$"""
                {
                  "location": { "name": "Warsaw" },
                  "forecast": {
                    "forecastday": [
                      { "date": "{{day:yyyy-MM-dd}}", "hour": {{System.Text.Json.JsonSerializer.Serialize(weatherApiHours)}} }
                    ]
                  }
                }
                """;
            var weatherApiHandler = HttpMessageHandlerReturn(weatherApiJson);
            var weatherApiHttpClient = new HttpClient(weatherApiHandler.Object)
            { BaseAddress = new Uri("http://weatherApi.local/") };

            var weatherApiHttpFactory = Substitute.For<IHttpClientFactory>();
            weatherApiHttpFactory.CreateClient().Returns(weatherApiHttpClient);
            weatherApiHttpFactory.CreateClient(Arg.Any<string>()).Returns(weatherApiHttpClient);

            var weatherApi = new WeatherApiProvider(weatherApiHttpFactory, options);


            var providers = new IWeatherProvider[] { openWeather, weatherApi, visualCrossing };
            cache = new SpyMemoryCache();

            var logger = NullLogger<WeatherService>.Instance;
            return new WeatherService(providers, cache, logger);
        }

        private static Mock<HttpMessageHandler> HttpMessageHandlerReturn(string json)
        {
            var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handler.Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });
            return handler;
        }

        private sealed class SpyMemoryCache : IMemoryCache
        {
            private readonly MemoryCache _inner = new(new MemoryCacheOptions());

            public int TryGetValueCalls { get; private set; }
            public int CreateEntryCalls { get; private set; }

            public bool TryGetValue(object key, out object value)
            {
                TryGetValueCalls++;
                return _inner.TryGetValue(key, out value);
            }

            public ICacheEntry CreateEntry(object key)
            {
                CreateEntryCalls++;
                return _inner.CreateEntry(key);
            }

            public void Remove(object key) => _inner.Remove(key);
            public void Dispose() => _inner.Dispose();
        }


        [Fact]
        public async Task Should_return_forecasts_from_all_providers()
        {
            // Arrange
            var service = SetupDependencies(out var cache);

            // Act
            var result = await service.GetAggregatedForecastsAsync("PL", "Warsaw", DateTime.UtcNow.Date);

            // Assert
            result.OpenWeatherForecast.Should().HaveCount(mockOpenWeather.Count);
            result.WeatherApiForecast.Should().HaveCount(mockWeatherApi.Count);
            result.VisualCrossingForecast.Should().HaveCount(mockVisualCrossing.Count);
        }

        [Fact]
        public async Task Should_cache_responses()
        {
            // Arrange
            var date = DateTime.UtcNow.Date;
            var service = SetupDependencies(out var cache);
            var spy = (SpyMemoryCache)cache;

            // Act
            var result = await service.GetAggregatedForecastsAsync("PL", "Warsaw", date);
            var newResult = await service.GetAggregatedForecastsAsync("PL", "Warsaw", date);

            // Assert
            result.OpenWeatherForecast.Should().BeSameAs(newResult.OpenWeatherForecast);
            result.WeatherApiForecast.Should().BeSameAs(newResult.WeatherApiForecast);
            result.VisualCrossingForecast.Should().BeSameAs(newResult.VisualCrossingForecast);

            spy.TryGetValueCalls.Should().Be(6);

            spy.CreateEntryCalls.Should().Be(3);
        }
    }
}
