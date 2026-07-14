using Microsoft.AspNetCore.Mvc;
using Vessel_Page.Models;
using Vessel_Page.Services;

namespace Vessel_Page.Controllers
{
    public class VesselController : Controller
    {
        private readonly IVesselService _service;
        public VesselController(IVesselService service) => _service = service;

        public async Task<IActionResult> Index()
        {
            var vessels = await _service.GetAllVesselsAsync();
            return View(vessels);
        }

        public async Task<IActionResult> Details(int id)
        {
            var vessel = await _service.GetVesselByIdAsync(id);
            if (vessel == null) return NotFound();
            return View(vessel);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Vessels vessel)
        {
            await _service.CreateVesselAsync(vessel);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vessel = await _service.GetVesselByIdAsync(id);
            if (vessel == null) return NotFound();
            return View(vessel);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Vessels vessel)
        {
            await _service.UpdateVesselAsync(vessel);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var vessel = await _service.GetVesselByIdAsync(id);
            if (vessel == null) return NotFound();
            return View(vessel);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteVesselAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}