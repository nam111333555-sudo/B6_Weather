using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string ForecastUrl = "https://api.weatherapi.com/v1/forecast.json";
    private const string SearchUrl = "https://api.weatherapi.com/v1/search.json";

    private static readonly Dictionary<string, string> DayNames = new()
    {
        ["Monday"] = "Thứ Hai", ["Tuesday"] = "Thứ Ba", ["Wednesday"] = "Thứ Tư",
        ["Thursday"] = "Thứ Năm", ["Friday"] = "Thứ Sáu", ["Saturday"] = "Thứ Bảy", ["Sunday"] = "Chủ Nhật"
    };

    public WeatherService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["WeatherApi:ApiKey"] ?? "";
    }

    private bool IsKeyConfigured() =>
        !string.IsNullOrWhiteSpace(_apiKey) && _apiKey != "YOUR_API_KEY_HERE";

    public async Task<WeatherViewModel> GetWeatherAsync(string query, int forecastDays = 5)
    {
        var model = new WeatherViewModel { SearchQuery = query };

        if (!IsKeyConfigured())
        {
            model.ErrorMessage = "API key chưa được cấu hình. Mở appsettings.json và thay 'YOUR_API_KEY_HERE' bằng key từ weatherapi.com.";
            return model;
        }

        try
        {
            var url = $"{ForecastUrl}?key={_apiKey}&q={Uri.EscapeDataString(query)}&days={forecastDays}&aqi=no&alerts=no&lang=vi";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                model.ErrorMessage = await ParseApiError(response);
                return model;
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            var location = root.GetProperty("location");
            var current = root.GetProperty("current");
            var condition = current.GetProperty("condition");

            model.LocationName = location.GetProperty("name").GetString() ?? "";
            model.Country = location.GetProperty("country").GetString() ?? "";
            model.Region = location.GetProperty("region").GetString() ?? "";
            model.LocalTime = location.GetProperty("localtime").GetString() ?? "";
            model.TempC = current.GetProperty("temp_c").GetDouble();
            model.FeelsLikeC = current.GetProperty("feelslike_c").GetDouble();
            model.Humidity = current.GetProperty("humidity").GetInt32();
            model.WindKph = current.GetProperty("wind_kph").GetDouble();
            model.WindDir = current.GetProperty("wind_dir").GetString() ?? "";
            model.VisibilityKm = current.GetProperty("vis_km").GetDouble();
            model.Uv = (int)current.GetProperty("uv").GetDouble();
            model.Condition = condition.GetProperty("text").GetString() ?? "";
            model.ConditionIcon = "https:" + condition.GetProperty("icon").GetString();

            foreach (var dayEl in root.GetProperty("forecast").GetProperty("forecastday").EnumerateArray())
            {
                var dateStr = dayEl.GetProperty("date").GetString() ?? "";
                var date = DateTime.Parse(dateStr);
                var day = dayEl.GetProperty("day");
                var dayCond = day.GetProperty("condition");

                var engName = date.ToString("dddd");
                var viName = DayNames.TryGetValue(engName, out var vi) ? vi : engName;
                if (date.Date == DateTime.Today) viName = "Hôm nay";

                model.Forecast.Add(new ForecastDay
                {
                    Date = date.ToString("dd/MM"),
                    DayName = viName,
                    MaxTempC = day.GetProperty("maxtemp_c").GetDouble(),
                    MinTempC = day.GetProperty("mintemp_c").GetDouble(),
                    AvgHumidity = (int)day.GetProperty("avghumidity").GetDouble(),
                    MaxWindKph = day.GetProperty("maxwind_kph").GetDouble(),
                    ChanceOfRain = day.GetProperty("daily_chance_of_rain").GetInt32(),
                    Condition = dayCond.GetProperty("text").GetString() ?? "",
                    ConditionIcon = "https:" + dayCond.GetProperty("icon").GetString()
                });
            }
        }
        catch (Exception ex)
        {
            model.ErrorMessage = $"Lỗi khi lấy dữ liệu: {ex.Message}";
        }

        return model;
    }

    public async Task<List<CitySearchResult>> SearchCitiesAsync(string query)
    {
        if (!IsKeyConfigured() || string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return [];

        try
        {
            var url = $"{SearchUrl}?key={_apiKey}&q={Uri.EscapeDataString(query)}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return [];

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            return doc.RootElement.EnumerateArray().Select(item => new CitySearchResult
            {
                Name = item.GetProperty("name").GetString() ?? "",
                Region = item.GetProperty("region").GetString() ?? "",
                Country = item.GetProperty("country").GetString() ?? "",
                Lat = item.GetProperty("lat").GetDouble(),
                Lon = item.GetProperty("lon").GetDouble()
            }).ToList();
        }
        catch
        {
            return [];
        }
    }

    private static async Task<string> ParseApiError(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.GetProperty("error").GetProperty("message").GetString()
                   ?? "Không tìm thấy địa điểm.";
        }
        catch
        {
            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => "API key không hợp lệ. Kiểm tra lại key trong appsettings.json.",
                System.Net.HttpStatusCode.Forbidden => "API key bị từ chối. Kiểm tra lại key trong appsettings.json.",
                System.Net.HttpStatusCode.BadRequest => "Không tìm thấy địa điểm. Hãy thử tên khác.",
                _ => $"Lỗi từ máy chủ ({(int)response.StatusCode}). Vui lòng thử lại."
            };
        }
    }
}
