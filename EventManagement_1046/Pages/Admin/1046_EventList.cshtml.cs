using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

namespace EventManagement_1046.Pages.Admin
{
    public class EventList1046Model : PageModel
    {
        public List<string> MockTitles { get; set; } = new();

        public void OnGet()
        {
            MockTitles = new List<string>
            {
                "Tech Expo",
                "Startup Meetup",
                "AI Workshop"
            };
        }
    }
}
