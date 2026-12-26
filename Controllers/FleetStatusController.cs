namespace AeroFleetLens.Controllers;
using AeroFleetLens.Services;
using Microsoft.AspNetCore.Mvc;
using AeroFleetLens.ViewModels;

public class FleetStatusController: Controller
{
    private readonly FleetStatusService _fleetStatusService;

    public FleetStatusController(FleetStatusService fleetStatusService)
    {
        _fleetStatusService = fleetStatusService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var viewModel = await _fleetStatusService.GetFleetStatusAsync();
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var viewModel = await _fleetStatusService.GetUpdateModelAsync(id);

        if (viewModel == null)
        {
            return NotFound();
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        [Bind("AircraftId, NewStatus, Notes")] UpdateStatusViewModel viewModel)
    {
        var aircraft = await _fleetStatusService.GetUpdateModelAsync(viewModel.AircraftId);

        if (aircraft == null)
        {
            return NotFound();
        }

        viewModel.Registration = aircraft.Registration;
        viewModel.Model = aircraft.Model;
        viewModel.CurrentStatus = aircraft.CurrentStatus;
        
        if (!ModelState.IsValid || !viewModel.NewStatus.HasValue) 
        { 
            return View(viewModel);
        }

        var result = await _fleetStatusService.UpdateStatusAsync(
            viewModel.AircraftId,
            viewModel.NewStatus.Value,
            viewModel.Notes);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            
            return View(viewModel);
        }
        
        TempData["SuccessMessage"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> History(int id)
    {
        var viewModel = await _fleetStatusService.GetHistoryAsync(id);

        if (viewModel == null)
        {
            return NotFound();
        }
        return View(viewModel);
    }
} 