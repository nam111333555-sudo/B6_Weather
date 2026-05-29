namespace WeatherApp.Models;

public class CitySearchResult
{
    public string Name { get; set; } = "";
    public string Region { get; set; } = "";
    public string Country { get; set; } = "";
    public double Lat { get; set; }
    public double Lon { get; set; }
    public string Display => string.IsNullOrEmpty(Region)
        ? $"{Name}, {Country}"
        : $"{Name}, {Region}, {Country}";
}
