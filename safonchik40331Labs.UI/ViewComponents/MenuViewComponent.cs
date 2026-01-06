using Microsoft.AspNetCore.Mvc;

namespace safonchik40331Labs.UI.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            ViewData["Controller"] = Request.RouteValues["controller"]
            ?.ToString()
            ?.ToLower()
            ?? string.Empty;
            ViewData["Area"] = Request.RouteValues["area"]
            ?.ToString()
            ?.ToLower()
            ?? string.Empty;
            ViewData["Title"] = "Your Title Here"; // Add this line for the title
            return View();
        }
    }
}