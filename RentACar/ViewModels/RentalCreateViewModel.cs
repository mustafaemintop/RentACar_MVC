using System.ComponentModel.DataAnnotations;

namespace RentACar.ViewModels;

// Model for the rental confirmation form. The Rental entity is never bound directly:
// UserId and TotalPrice must be set on the server, never taken from the form.
public class RentalCreateViewModel
{
    public int CarId { get; set; }

    [Range(1, 30, ErrorMessage = "Must be between 1 and 30 days.")]
    public int Days { get; set; } = 1;

    [Range(1, int.MaxValue, ErrorMessage = "Please select a branch.")]
    public int LocationId { get; set; }

    // Display-only values. They are not posted back, so they stay nullable
    // (otherwise ModelState would report them as required on POST).
    public string? CarTitle { get; set; }
    public string? ImageUrl { get; set; }
    public int DailyPrice { get; set; }
    public int StockCount { get; set; }
}
