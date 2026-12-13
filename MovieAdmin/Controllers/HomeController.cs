using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieAdmin.Models;
using System.Diagnostics;

namespace MovieAdmin.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieAdminContext _context;

        public HomeController(MovieAdminContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // counts for the dashboard, only for signed in staff
            if (User.IsInRole("Administrator") || User.IsInRole("Critic"))
            {
                ViewData["Movies"] = await _context.Movie.CountAsync();
                ViewData["Reviews"] = await _context.CriticReview.CountAsync();
                ViewData["Drafts"] = await _context.CriticReview.CountAsync(r => !r.IsPublished);
                ViewData["Genres"] = await _context.Genre.CountAsync();
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
