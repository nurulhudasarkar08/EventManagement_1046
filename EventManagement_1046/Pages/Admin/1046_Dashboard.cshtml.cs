using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagement_1046.Pages.Admin
{
    [Authorize]
    public class Dashboard1046Model : PageModel
    {
        public void OnGet()
        {
        }
    }
}
