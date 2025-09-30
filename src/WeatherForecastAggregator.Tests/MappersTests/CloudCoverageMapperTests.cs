using FluentAssertions;
using WeatherForecastAggregator.Mappers;
using Xunit;

namespace WeatherForecastAggregator.Tests.MappersTests
{
    public class CloudCoverageMapperTests
    {
        [Theory]
        [InlineData(0, "Clear")]
        [InlineData(49, "Partly Cloudy")]
        [InlineData(79, "Mostly Cloudy")]
        [InlineData(80, "Overcast")]
        public void ToDescription_ShouldReturnCorrectDescription(double cloudCoverage, string expectedDescription)
        {
            CloudCoverageMapper.ToDescription(cloudCoverage).Should().Be(expectedDescription);
        }
    }
}
