using WeatherForecastAggregator.Configuration;
using WeatherForecastAggregator.Interfaces;
using WeatherForecastAggregator.Providers;
using WeatherForecastAggregator.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient();
builder.Services.AddMemoryCache();

builder.Services.Configure<WeatherForecastAggregatorSettings>(
    builder.Configuration.GetSection("WeatherAggregatorSettings"));


builder.Services.AddScoped<IWeatherProvider, OpenWeatherProvider>();
builder.Services.AddScoped<IWeatherProvider, WeatherApiProvider>();
builder.Services.AddScoped<IWeatherProvider, VisualCrossingProvider>();
builder.Services.AddScoped<IWeatherService, WeatherService>();

var app = builder.Build();

var runningInContainer = builder.Configuration.GetValue<bool>("DOTNET_RUNNING_IN_CONTAINER");
if (!runningInContainer)
{
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
