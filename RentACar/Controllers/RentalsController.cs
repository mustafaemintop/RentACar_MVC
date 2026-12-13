using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RentACar.Data;
using RentACar.Models;
using RentACar.ViewModels;

namespace RentACar.Controllers;

// Rental lifecycle: create a rental, list the user's active rentals,
// show the admin revenue list and handle "returned" (stock increase).
public class RentalsController : Controller
{
    private readonly CarRentalDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public RentalsController(CarRentalDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: /Rentals/Create?carId=5
    // Shows the confirmation page for the selected car; out-of-stock cars are sent back to details.
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Create(int carId)
    {
        var car = await _context.Cars.Include(c => c.Brand).FirstOrDefaultAsync(c => c.Id == carId);
        if (car == null)
        {
            return NotFound();
        }

        if (car.StockCount <= 0)
        {
            TempData["Error"] = "This car is out of stock.";
            return RedirectToAction("Details", "Cars", new { id = carId });
        }

        var vm = new RentalCreateViewModel
        {
            CarId = car.Id,
            CarTitle = $"{car.Brand!.Name} {car.ModelName}",
            DailyPrice = car.DailyPrice,
            StockCount = car.StockCount,
            ImageUrl = car.ImageUrl
        };

        await FillLocationsAsync();
        return View(vm);
    }

    // POST: /Rentals/Create
    // Recalculates the price on the server (form values are not trusted) and decreases stock by one.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> Create(RentalCreateViewModel vm)
    {
        var car = await _context.Cars.Include(c => c.Brand).FirstOrDefaultAsync(c => c.Id == vm.CarId);
        if (car == null)
        {
            return NotFound();
        }

        if (car.StockCount <= 0)
        {
            TempData["Error"] = "This car is out of stock.";
            return RedirectToAction("Details", "Cars", new { id = vm.CarId });
        }

        if (!await _context.Locations.AnyAsync(l => l.Id == vm.LocationId))
        {
            ModelState.AddModelError(nameof(vm.LocationId), "Invalid branch.");
        }

        if (!ModelState.IsValid)
        {
            // Refill the display-only fields and the dropdown before showing the form again.
            vm.CarTitle = $"{car.Brand!.Name} {car.ModelName}";
            vm.DailyPrice = car.DailyPrice;
            vm.StockCount = car.StockCount;
            vm.ImageUrl = car.ImageUrl;
            await FillLocationsAsync();
            return View(vm);
        }

        var rental = new Rental
        {
            CarId = car.Id,
            LocationId = vm.LocationId,
            UserId = _userManager.GetUserId(User)!,
            UserEmail = User.Identity!.Name!,
            Days = vm.Days,
            TotalPrice = vm.Days * car.DailyPrice, // Backend calculation; the form never sends a price.
            RentalDate = DateTime.Now,
            IsReturned = false
        };

        car.StockCount -= 1;
        _context.Rentals.Add(rental);
        await _context.SaveChangesAsync(); // Stock and rental are written in a single transaction.

        TempData["Success"] = $"{car.Brand!.Name} {car.ModelName} was rented for {vm.Days} day(s).";
        return RedirectToAction(nameof(MyRentals));
    }

    // GET: /Rentals/MyRentals
    // Lists only the signed-in user's active (not yet returned) rentals.
    [Authorize(Roles = "User")]
    public async Task<IActionResult> MyRentals()
    {
        var userId = _userManager.GetUserId(User);

        var rentals = await _context.Rentals
            .Include(r => r.Car!.Brand)
            .Include(r => r.Location)
            .Where(r => r.UserId == userId && !r.IsReturned)
            .OrderByDescending(r => r.RentalDate)
            .ToListAsync();

        return View(rentals);
    }

    // GET: /Rentals/AdminRentals
    // Admin list of all rentals; revenue includes returned rentals because that money was earned.
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AdminRentals()
    {
        var rentals = await _context.Rentals
            .Include(r => r.Car!.Brand)
            .Include(r => r.Location)
            .OrderByDescending(r => r.RentalDate)
            .ToListAsync();

        ViewBag.TotalRevenue = await _context.Rentals.SumAsync(r => r.TotalPrice);
        ViewBag.ActiveCount = await _context.Rentals.CountAsync(r => !r.IsReturned);

        return View(rentals);
    }

    // POST: /Rentals/ReturnCar
    // Marks the rental as returned and increases stock by one; a second submit is ignored.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ReturnCar(int rentalId)
    {
        var rental = await _context.Rentals.Include(r => r.Car).FirstOrDefaultAsync(r => r.Id == rentalId);
        if (rental == null)
        {
            return NotFound();
        }

        if (rental.IsReturned)
        {
            // Prevents stock from increasing twice on a double click.
            TempData["Error"] = "This rental has already been returned.";
            return RedirectToAction(nameof(AdminRentals));
        }

        rental.IsReturned = true;
        rental.ReturnDate = DateTime.Now;
        rental.Car!.StockCount += 1;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Car returned, stock updated.";
        return RedirectToAction(nameof(AdminRentals));
    }

    // Fills the branch dropdown; ordered by city so the list stays readable and stable.
    private async Task FillLocationsAsync()
    {
        ViewBag.Locations = new SelectList(
            await _context.Locations.OrderBy(l => l.City).ToListAsync(), "Id", "Name");
    }
}
