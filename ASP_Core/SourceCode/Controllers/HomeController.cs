using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using _31241027671_TranQuangKhai.Data;
using _31241027671_TranQuangKhai.Models;

namespace _31241027671_TranQuangKhai.Controllers;

public class HomeController(ApplicationDbContext context) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var movies = await context.Movies
            .AsNoTracking()
            .Include(movie => movie.GenreObj)
            .OrderByDescending(movie => movie.ID)
            .Take(5)
            .ToListAsync(cancellationToken);

        return View(movies);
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
