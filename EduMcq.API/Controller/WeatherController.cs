using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace EduMcq.API.Controllers;

[ApiController]
[Route("api")]
public class WeatherController : ControllerBase
{
    public class WeatherForecast
    {
        public WeatherForecast(DateTime date, int temperatureC, string? summary)
        {
            Date = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            TemperatureC = temperatureC;
            Summary = summary;
        }

        public string Date { get; }
        public int TemperatureC { get; }
        public string? Summary { get; }
        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    }



    [HttpGet("weatherforecast")]
    public async Task<IActionResult> GetWeatherForecast()
    {
        var random = new Random();

        var summaries = new[]
        {
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateTime.Now.AddDays(index),
                    random.Next(-20, 55),
                    summaries[random.Next(summaries.Length)]
                ))
                .ToArray();
        return Ok(forecast);
    }
}
