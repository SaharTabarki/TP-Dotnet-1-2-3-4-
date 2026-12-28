
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IRentalService _rentalService;

        public MovieController(
            IMovieService movieService,
            IRentalService rentalService)
        {
            _movieService = movieService;
            _rentalService = rentalService;
        }

        // GET: Movie
        public async Task<IActionResult> Index()
        {
            var movies = await _movieService.GetAllMoviesOrderedAsync();

            return View(movies);
        }

        // GET: Movie/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movies = await _movieService.GetAllMoviesOrderedAsync();

            var movie = movies.FirstOrDefault(m => m.Id == id.Value);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movie/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movie/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            // La création sera ajoutée au MovieService.
            return RedirectToAction(nameof(Index));
        }

        // GET: Movie/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movies = await _movieService.GetAllMoviesOrderedAsync();

            var movie = movies.FirstOrDefault(m => m.Id == id.Value);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movie/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(movie);
            }

            // La modification sera ajoutée au MovieService.
            return RedirectToAction(nameof(Index));
        }

        // GET: Movie/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movies = await _movieService.GetAllMoviesOrderedAsync();

            var movie = movies.FirstOrDefault(m => m.Id == id.Value);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movie/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            // La suppression sera ajoutée au MovieService.
            return RedirectToAction(nameof(Index));
        }

        // GET: Movie/ProtectedPage
        [Authorize]
        public IActionResult ProtectedPage()
        {
            return Content("You are authenticated!");
        }
    }
}
