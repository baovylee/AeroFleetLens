namespace AeroFleetLens.Controllers;
using AeroFleetLens.Services;
using Microsoft.AspNetCore.Mvc;


public class AnalyticsController : Controller
{
    private readonly AnalyticsService _analyticsService;

    public AnalyticsController(
        AnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var viewModel = await _analyticsService.GetDashboardAsync();
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Data()
    {
        var viewModel = await _analyticsService.GetDashboardAsync();
        return Json(viewModel);
    }
}