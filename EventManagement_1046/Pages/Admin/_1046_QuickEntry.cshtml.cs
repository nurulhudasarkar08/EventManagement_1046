// PSEUDOCODE / PLAN:
// 1. Create a PageModel class named `_1046_QuickEntryModel` in the namespace `EventManagement_1046.Pages.Admin`
// 2. Define a bindable `NewEvent` property typed to an inner `EventInput` class that matches the Razor form fields:
//    - Title (required string)
//    - Date (DateTime)
//    - IsCanceled (bool)
//    - VenueId (int, must be >= 1)
//    - Notes (optional string)
// 3. Add data annotations for server-side validation (Required, Range, DataType where appropriate).
// 4. Implement `OnPost` to validate the model state. If invalid, return `Page()` so validation errors display.
// 5. On success, set a TempData success message and redirect back to the same page to show the message.
// 6. Keep the file minimal and self-contained so the Razor page's `@model` resolves correctly and CS0234 is fixed.

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EventManagement_1046.Pages.Admin
{
    public class _1046_QuickEntryModel : PageModel
    {
        [BindProperty]
        public EventInput NewEvent { get; set; } = new EventInput();

        public void OnGet()
        {
            // initialize defaults if needed
            if (NewEvent.Date == default)
            {
                NewEvent.Date = DateTime.Now;
            }
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // TODO: persist NewEvent to database or service here.
            // For now, simulate success and show TempData message.
            TempData["SuccessMessage"] = "Event saved successfully.";

            // Redirect to GET so the form is cleared and the success message displays.
            return RedirectToPage();
        }

        public class EventInput
        {
            [Required(ErrorMessage = "Title is required.")]
            [Display(Name = "Title")]
            public string? Title { get; set; }

            [Required(ErrorMessage = "Date is required.")]
            [DataType(DataType.DateTime)]
            [Display(Name = "Date")]
            public DateTime Date { get; set; }

            [Display(Name = "Is Canceled")]
            public bool IsCanceled { get; set; }

            [Required(ErrorMessage = "VenueId is required.")]
            [Range(1, int.MaxValue, ErrorMessage = "Please enter a valid venue id (>= 1).")]
            [Display(Name = "Venue Id")]
            public int VenueId { get; set; }

            [Display(Name = "Notes")]
            public string? Notes { get; set; }
        }
    }
}