using MediatR;

namespace GlobalWeather.Application.Features.Queries;

public record GetWeatherQuery(string City) : IRequest<int>;

public class GetWeatherHandler : IRequestHandler<GetWeatherQuery, int>
{
    // Burada gerçek bir API'den veri çekiliyormuş gibi simüle ediyoruz
    public Task<int> Handle(GetWeatherQuery request, CancellationToken cancellationToken)
    {
        var random = new Random();
        int temp = request.City.ToLower() == "istanbul" ? 22 : random.Next(10, 35);
        return Task.FromResult(temp);
    }
}