
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Data;

namespace ASPCoreFirstApp.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Injection du DbContext
        public GenreController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Genre
        public async Task<IActionResult> Index()
        {
            var genres = await _context.Genres.ToListAsync();

            return View(genres);
        }
        // GET: /Genre/Create
public IActionResult Create()
{
    return View();
}
 
 
        // POST: /Genre/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Genre genre)
        {
            if (ModelState.IsValid)
            {
                _context.Add(genre);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(genre);
        }





    }
}
