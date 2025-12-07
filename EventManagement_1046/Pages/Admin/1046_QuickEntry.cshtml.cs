using EventManagement_1046.Data;
using EventManagement_1046.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EventManagement_1046.Pages.Admin
{
    public class QuickEntry1046Model : PageModel
    {
        private readonly ApplicationDbContext _context;

        public QuickEntry1046Model(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public _1046_Event NewEvent { get; set; } = new();

        public void OnGet() { }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Events_1046.Add(NewEvent);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Event saved successfully!";
            return RedirectToPage("/Admin/1046_QuickEntry");
        }
    }
}
