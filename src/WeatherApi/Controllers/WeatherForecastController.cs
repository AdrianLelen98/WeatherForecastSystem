using Microsoft.AspNetCore.Mvc;
using WeatherForecastAggregator.Interfaces;

namespace WeatherForecastAggregator.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController(IWeatherService weatherService) : ControllerBase
    {
        private readonly IWeatherService _weatherService = weatherService;

        [HttpGet("weatherForecast")]
        public async Task<IActionResult> GetForecastAsync([FromQuery] string country, [FromQuery] string city, [FromQuery] DateTime date)
        {
            if (string.IsNullOrEmpty(country))
                return BadRequest("Country is required.");

            if (string.IsNullOrEmpty(city))
                return BadRequest("City is required.");

            var forecast = await _weatherService.GetAggregatedForecastsAsync(country, city, date);

            return Ok(forecast);
        }

        [HttpGet("health")]
        public IActionResult HealthCheck()
        {
            return Ok("Healthy");
        }
    }
}
