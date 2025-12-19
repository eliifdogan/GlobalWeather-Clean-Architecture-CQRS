using Microsoft.AspNetCore.Mvc;
using MediatR;
using GlobalWeather.Application.Features.Queries;

namespace GlobalWeather.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IMediator _mediator;

    public WeatherController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{city}")]
    public async Task<IActionResult> GetWeather(string city)
    {
        var result = await _mediator.Send(new GetWeatherQuery(city));
        return Ok(new { City = city, Temperature = result, Unit = "Celsius" });
    }
}