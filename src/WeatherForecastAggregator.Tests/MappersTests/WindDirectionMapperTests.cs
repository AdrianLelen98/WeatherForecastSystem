using FluentAssertions;
using WeatherForecastAggregator.Mappers;
using Xunit;

namespace WeatherForecastAggregator.Tests.MappersTests
{
    public class WindDirectionMapperTests
    {
        [Theory]
        [InlineData(0, "N")]
        [InlineData(44, "NE")]
        [InlineData(90, "E")]
        [InlineData(135, "SE")]
        [InlineData(180, "S")]
        [InlineData(225, "SW")]
        [InlineData(270, "W")]
        [InlineData(315, "NW")]
        [InlineData(359, "N")]
        public void Map_Returns_Correct_Compass(int deg, string expected)
        {
            WindDirectionMapper.ToDescription(deg).Should().Be(expected);
        }

        [Theory]
        [InlineData(720)]
        [InlineData(-1)]
        public void Map_Throws_On_OutOfRange(int deg)
        {
            Action act = () => WindDirectionMapper.ToDescription(deg);
            act.Should().Throw<ArgumentOutOfRangeException>();
        }

    }
}
