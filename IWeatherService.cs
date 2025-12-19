namespace GlobalWeather.Application.Interfaces;

public interface IWeatherService
{
    Task<IEnumerable<string>> GetCitiesAsync();
    Task<int> GetTemperatureAsync(string city);
}