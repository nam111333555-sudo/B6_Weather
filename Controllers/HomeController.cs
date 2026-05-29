using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.Controllers;

public class HomeController : Controller
{
    private readonly IWeatherService _weatherService;

    public HomeController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    public IActionResult Index()
    {
        return View(new WeatherViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Index(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            ViewBag.Error = "Vui lòng nhập tên thành phố hoặc tọa độ.";
            return View(new WeatherViewModel());
        }

        var result = await _weatherService.GetWeatherAsync(query.Trim());
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> SearchCities(string q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            return Json(Array.Empty<object>());

        var results = await _weatherService.SearchCitiesAsync(q.Trim());
        return Json(results);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
