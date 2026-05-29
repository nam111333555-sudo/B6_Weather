namespace WeatherApp.Models;

public class WeatherViewModel
{
    public string SearchQuery { get; set; } = "";
    public string LocationName { get; set; } = "";
    public string Country { get; set; } = "";
    public string Region { get; set; } = "";
    public double TempC { get; set; }
    public string Condition { get; set; } = "";
    public string ConditionIcon { get; set; } = "";
    public int Humidity { get; set; }
    public double WindKph { get; set; }
    public string WindDir { get; set; } = "";
    public double FeelsLikeC { get; set; }
    public string LocalTime { get; set; } = "";
    public int Uv { get; set; }
    public double VisibilityKm { get; set; }
    public List<ForecastDay> Forecast { get; set; } = new();
    public string? ErrorMessage { get; set; }
}

public class ForecastDay
{
    public string Date { get; set; } = "";
    public string DayName { get; set; } = "";
    public double MaxTempC { get; set; }
    public double MinTempC { get; set; }
    public string Condition { get; set; } = "";
    public string ConditionIcon { get; set; } = "";
    public int AvgHumidity { get; set; }
    public double MaxWindKph { get; set; }
    public int ChanceOfRain { get; set; }
}
