using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagement_1046.Pages.Admin
{
    public class _1046_WelcomeModel : PageModel
    {
        // Expose current date/time for the Razor page
        public DateTime CurrentDateTime { get; private set; }

        public void OnGet()
        {
            ViewData["Title"] = "Welcome";
            CurrentDateTime = DateTime.Now;
        }
    }
}
