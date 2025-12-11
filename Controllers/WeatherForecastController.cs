using Microsoft.AspNetCore.Mvc;

namespace CURSOS_PLATZI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;
    // CREANDO COLECCION ESTATICA PARA GURDAR DATOS EN MEMORIA
    private static List<WeatherForecast> ListWeatherForecast = new List<WeatherForecast>();

    public WeatherForecastController(ILogger<WeatherForecastController> logger) // constructor del controlador
    {
        _logger = logger;
        if(ListWeatherForecast == null || !ListWeatherForecast.Any()) // Si ListWeatherForecast es nula o la lista contiene algun registro
            {
                ListWeatherForecast = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToList();
        } 
    }

    [HttpGet(Name = "GetWeatherForecast")]
    [Route("[action]")]
    public IEnumerable<WeatherForecast> Get()
    {
        return ListWeatherForecast;
    }

    // CREANDO METODO POST
    [HttpPost]
    public IActionResult Post(WeatherForecast weatherForecast)
    {
        ListWeatherForecast.Add(weatherForecast);
        return Ok();
    }

    [HttpDelete("{index}")]
    public IActionResult Delete(int index)
    {
        ListWeatherForecast.RemoveAt(index);
        return Ok();
    }

}
