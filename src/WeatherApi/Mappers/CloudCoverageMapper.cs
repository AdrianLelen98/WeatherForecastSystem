namespace WeatherForecastAggregator.Mappers
{
    public class CloudCoverageMapper
    {
        public static string ToDescription(double cloudCoverage)
        {
            return cloudCoverage switch
            {
                < 20 => "Clear",
                < 50 => "Partly Cloudy",
                < 80 => "Mostly Cloudy",
                _ => "Overcast"
            };
        }
    }
}
