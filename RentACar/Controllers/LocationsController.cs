using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;

namespace RentACar.Controllers;

// Branch (Location) management, admin only.
// Branches that have rentals cannot be deleted because of the Restrict relationship.
[Authorize(Roles = "Admin")]
public class LocationsController : Controller
{
    private readonly CarRentalDbContext _context;

    public LocationsController(CarRentalDbContext context)
    {
        _context = context;
    }

    // GET: /Locations
    // Lists branches ordered by city together with their rental counts.
    public async Task<IActionResult> Index()
    {
        var locations = await _context.Locations
            .Include(l => l.Rentals)
            .OrderBy(l => l.City)
            .ToListAsync();

        return View(locations);
    }

    // GET: /Locations/Create
    // Shows the empty branch form.
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Locations/Create
    // Validates and saves a new branch, then redirects to the list (PRG).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Location location)
    {
        if (!ModelState.IsValid)
        {
            return View(location);
        }

        _context.Locations.Add(location);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Branch created.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Locations/Edit/5
    // Loads the branch to edit; returns 404 when it does not exist.
    public async Task<IActionResult> Edit(int id)
    {
        var location = await _context.Locations.FindAsync(id);
        if (location == null)
        {
            return NotFound();
        }

        return View(location);
    }

    // POST: /Locations/Edit/5
    // Secure update: fetch the tracked entity and copy fields instead of updating the posted entity.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Location form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var location = await _context.Locations.FindAsync(id);
        if (location == null)
        {
            return NotFound();
        }

        location.Name = form.Name;
        location.City = form.City;
        location.Address = form.Address;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Branch updated.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Locations/Delete/5
    // Shows the delete confirmation; the view warns and hides the button when rentals exist.
    public async Task<IActionResult> Delete(int id)
    {
        var location = await _context.Locations
            .Include(l => l.Rentals)
            .FirstOrDefaultAsync(l => l.Id == id);
        if (location == null)
        {
            return NotFound();
        }

        return View(location);
    }

    // POST: /Locations/Delete/5
    // Repeats the Restrict check on POST so a crafted request cannot reach the database error.
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await _context.Rentals.AnyAsync(r => r.LocationId == id))
        {
            TempData["Error"] = "This branch has rentals and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }

        var location = await _context.Locations.FindAsync(id);
        if (location == null)
        {
            return NotFound();
        }

        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Branch deleted.";
        return RedirectToAction(nameof(Index));
    }
}
