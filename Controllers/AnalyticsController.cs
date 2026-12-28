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

    [HttpGet]
    public async Task<IActionResult> Trends(int days = 7)
    {
        if (!ModelState.IsValid || (days != 7 && days != 14 && days != 30))
        {
            return BadRequest(new
            {
                message = "Days must be 7, 14, or 30."
            });
        }

        var viewModel = await _analyticsService.GetHistoricalTrendAsync(days);
        
        return Json(viewModel);
    }
}