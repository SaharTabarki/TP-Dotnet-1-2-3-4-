
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ASPCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Movie
      
public async Task<IActionResult> Index(string sortOrder)
{
    // Préparer le prochain ordre de tri
    ViewBag.NameSortParm = sortOrder == "name_asc"
        ? "name_desc"
        : "name_asc";

    // Récupérer les films
    var movies = _context.Movies
        .Include(m => m.Genre)
        .AsNoTracking();

    // Appliquer le tri
    switch (sortOrder)
    {
        case "name_desc":
            movies = movies.OrderByDescending(m => m.Name);
            break;

        default:
            movies = movies.OrderBy(m => m.Name);
            break;
    }

    return View(await movies.ToListAsync());
}

        // GET: /Movie/Details/1
        public async Task<IActionResult> Details(int id)
        {
            Movie? movie = await _context.Movies
                .Include(m => m.Genre) // Inclure le genre associé
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }
      
        // GET: /Movie/Create
public async Task<IActionResult> Create()
{
    var genres = await _context.Genres.ToListAsync();

    ViewBag.GenreId = new SelectList(
        genres,
        "Id",
        "Name"
    );

    return View();
}

// POST: /Movie/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(
    [Bind("Name,GenreId")] Movie movie)
{
    if (!ModelState.IsValid)
    {
        var genres = await _context.Genres.ToListAsync();

        ViewBag.GenreId = new SelectList(
            genres,
            "Id",
            "Name",
            movie.GenreId
        );

        return View(movie);
    }

    _context.Movies.Add(movie);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

// GET: /Movie/Edit/1
public async Task<IActionResult> Edit(int? id)
{
    if (id == null)
    {
        return NotFound();
    }

    var movie = await _context.Movies.FindAsync(id);

    if (movie == null)
    {
        return NotFound();
    }

    ViewBag.GenreId = new SelectList(
        _context.Genres,
        "Id",
        "Name",
        movie.GenreId
    );

    return View(movie);
}

// POST: /Movie/Edit/1
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(
    int id,
    [Bind("Id,Name,GenreId")] Movie movie)
{
    if (id != movie.Id)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        ViewBag.GenreId = new SelectList(
            _context.Genres,
            "Id",
            "Name",
            movie.GenreId
        );

        return View(movie);
    }

    _context.Movies.Update(movie);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
// GET: Movie/Delete/5
public async Task<IActionResult> Delete(int? id)
{
    if (id == null)
    {
        return NotFound();
    }

    var movie = await _context.Movies
        .Include(m => m.Genre)
        .FirstOrDefaultAsync(m => m.Id == id);

    if (movie == null)
    {
        return NotFound();
    }

    return View(movie);
}
// POST: Movie/Delete/5
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var movie = await _context.Movies.FindAsync(id);

    if (movie != null)
    {
        _context.Movies.Remove(movie);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction(nameof(Index));
}



    }
}
