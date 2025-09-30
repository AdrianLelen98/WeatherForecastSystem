namespace WeatherForecastAggregator.Models
{
    public class VisualCrossingResponse
    {
        public string? ResolvedAddress { get; set; }
        public List<Day> Days { get; set; } = new();
        public class Day
        {
            public string Datetime { get; set; } = "";
            public List<Hour> Hours { get; set; } = [];
        }
        public class Hour
        {
            public string Datetime { get; set; } = "";
            public double? Temp { get; set; }
            public double? Humidity { get; set; }

            /// <summary>
            /// Wind speed in kilometers per hour (km/h)
            /// </summary>
            public double? Windspeed { get; set; }
            public double? Winddir { get; set; }
            public string? Conditions { get; set; }
            public double? Cloudcover { get; set; }
        }
    }

}
