using WeatherApp.Models;

namespace WeatherApp.Services;

public interface IWeatherService
{
    Task<WeatherViewModel> GetWeatherAsync(string query, int forecastDays = 5);
    Task<List<CitySearchResult>> SearchCitiesAsync(string query);
}
