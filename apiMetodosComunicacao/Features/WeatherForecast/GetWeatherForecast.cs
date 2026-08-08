namespace apiMetodosComunicacao.Features.WeatherForecast;

public static class GetWeatherForecast
{
    public static void MapGetWeatherForecast(this IEndpointRouteBuilder app)
    {
        app.MapGet("/weatherforecast", Handle)
            .WithName("GetWeatherForecast")
            .WithOpenApi();
    }

    private static WeatherForecastResponse[] Handle()
    {
        var summaries = new []
        {
            "Freezing",
            "Bracing",
            "Chilly",
            "Cool",
            "Mild",
            "Warm",
            "Balmy",
            "Hot",
            "Sweltering",
            "Scorching"  
        };

        return Enumerable.Range(1,5)
            .Select(index => 
                new WeatherForecastResponse(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
    }
}