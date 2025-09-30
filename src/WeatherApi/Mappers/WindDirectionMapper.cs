namespace WeatherForecastAggregator.Mappers
{
    public class WindDirectionMapper
    {
        public static string ToDescription(double degrees)
        {
            if (degrees < 0 || degrees >= 360)
            {
                throw new ArgumentOutOfRangeException(nameof(degrees), "Degrees must be between 0 and 359.");
            }
            return degrees switch
            {
                < 23 => "N",
                < 68 => "NE",
                < 113 => "E",
                < 158 => "SE",
                < 203 => "S",
                < 248 => "SW",
                < 293 => "W",
                < 338 => "NW",
                _ => "N"
            };

        }
    }
}