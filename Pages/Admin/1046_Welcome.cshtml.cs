// Plan (pseudocode):
// 1. Remove Razor markup from the code-behind file `Pages/Admin/1046_Welcome.cshtml.cs`.
// 2. Implement a minimal PageModel class `_1046_WelcomeModel` with an empty `OnGet` method.
// 3. Create the Razor page `Pages/Admin/1046_Welcome.cshtml` containing proper Razor directives:
//    - `@page` directive
//    - `@model` directive referring to the fully-qualified PageModel type
//    - set `ViewData["Title"]` inside a Razor code block
//    - static markup: headings and paragraphs, and render `@DateTime.Now`.
// 4. Ensure no Razor markup appears inside the C# file to eliminate compilation errors.
// 5. Keep usings minimal and the code well-formatted to match project conventions.

// ----------------------- file: Pages/Admin/1046_Welcome.cshtml.cs -----------------------
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EventManagement_1046.Pages.Admin
{
    public class _1046_WelcomeModel : PageModel
    {
        public void OnGet()
        {
            // No server-side initialization required for this simple page.
        }
    }
}

// ----------------------- file: Pages/Admin/1046_Welcome.cshtml -----------------------
// Note: Save the following content as a separate file: Pages/Admin/1046_Welcome.cshtml

@page
@model EventManagement_1046.Pages.Admin._1046_WelcomeModel
@{
    ViewData["Title"] = "Welcome";
}
<h2>Welcome to EventManagement_1046</h2>
<p>Current date and time: @DateTime.Now</p>
<p>This is a public page.</p>