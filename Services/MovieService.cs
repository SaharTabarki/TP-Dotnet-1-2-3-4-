using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        private readonly IGenericRepository<Genre, ApplicationDbContext>
            _genreRepository;

        private readonly IGenericRepository<Rental, RentalDbContext>
            _rentalRepository;

        private readonly IGenericRepository<Customer, RentalDbContext>
            _customerRepository;

        public MovieService(
            IMovieRepository movieRepository,
            IGenericRepository<Genre, ApplicationDbContext> genreRepository,
            IGenericRepository<Rental, RentalDbContext> rentalRepository,
            IGenericRepository<Customer, RentalDbContext> customerRepository)
        {
            _movieRepository = movieRepository;
            _genreRepository = genreRepository;
            _rentalRepository = rentalRepository;
            _customerRepository = customerRepository;
        }

        // =====================================================
        // I.4 - SERVICES ET LINQ
        // =====================================================

        // 1. Lister les films d'un genre
        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(
            int genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        // 2. Trier par nom puis par genre
        public async Task<IEnumerable<Movie>> GetAllMoviesOrderedAsync()
        {
            return await _movieRepository.Query()
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToListAsync();
        }

        // 3. Récupérer les films par GenreId
        public async Task<IEnumerable<Movie>> GetMoviesByGenreIdAsync(
            int genreId)
        {
            return await _movieRepository.GetByGenreAsync(genreId);
        }

        // 4. Films disponibles avec tri et pagination
        public async Task<IEnumerable<Movie>> GetAvailableMoviesByGenreAsync(
            int genreId,
            int pageNumber,
            int pageSize)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1)
                pageSize = 10;

            return await _movieRepository.Query()
                .Include(m => m.Genre)
                .Where(m => m.GenreId == genreId && m.IsAvailable)
                .OrderBy(m => m.Name)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // =====================================================
        // I.5 - LINQ AVANCÉ
        // =====================================================

        // 5. Select : projection vers un ViewModel
        public async Task<IEnumerable<MovieListItemVm>> GetMovieListAsync()
        {
            return await _movieRepository.Query()
                .Select(m => new MovieListItemVm
                {
                    Name = m.Name,
                    GenreName = m.Genre != null ? m.Genre.Name : "",
                    IsAvailable = m.IsAvailable
                })
                .ToListAsync();
        }

        // 6. GroupBy, Count, OrderByDescending
        // Compter les films par genre, y compris les genres sans film
        public async Task<IEnumerable<GenreMovieCountVm>>
            GetMovieCountByGenreAsync()
        {
            var movieCounts = _movieRepository.Query()
                .GroupBy(m => m.GenreId)
                .Select(g => new
                {
                    GenreId = g.Key,
                    MovieCount = g.Count()
                });

            return await _genreRepository.Query()
                .GroupJoin(
                    movieCounts,
                    genre => genre.Id,
                    count => count.GenreId,
                    (genre, counts) => new
                    {
                        genre,
                        counts
                    })
                .SelectMany(
                    x => x.counts.DefaultIfEmpty(),
                    (x, count) => new GenreMovieCountVm
                    {
                        GenreName = x.genre.Name,
                        MovieCount = count == null
                            ? 0
                            : count.MovieCount
                    })
                .OrderByDescending(g => g.MovieCount)
                .ToListAsync();
        }

        // 7. Where : filtres optionnels dynamiques
        public async Task<IEnumerable<Movie>> SearchAsync(
            string? keyword,
            int? genreId,
            bool onlyAvailable)
        {
            IQueryable<Movie> query = _movieRepository.Query();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string searchKeyword = keyword.Trim().ToLower();

                query = query.Where(m =>
                    m.Name.ToLower().Contains(searchKeyword));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m =>
                    m.GenreId == genreId.Value);
            }

            if (onlyAvailable)
            {
                query = query.Where(m => m.IsAvailable);
            }

            return await query
                .Include(m => m.Genre)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        // 8. Any : vérifier si un genre peut être supprimé
        public async Task<bool> CanDeleteGenreAsync(int genreId)
        {
            bool hasMovies = await _movieRepository.Query()
                .AnyAsync(m => m.GenreId == genreId);

            return !hasMovies;
        }

        // 9. OrderByDescending et Take
        // Récupérer les n dernières locations d'un client
        public async Task<IEnumerable<Rental>> GetLastRentalsAsync(
            int customerId,
            int n)
        {
            if (n < 1)
                return Enumerable.Empty<Rental>();

            return await _rentalRepository.Query()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Take(n)
                .ToListAsync();
        }

        // 10. GroupBy, Count et Take
        // Récupérer les films les plus loués
        public async Task<IEnumerable<MostRentedMovieVm>>
            GetMostRentedMoviesAsync(int top)
        {
            if (top < 1)
                return Enumerable.Empty<MostRentedMovieVm>();

            // Première base : calculer le nombre de locations par MovieId
            var rentalCounts = await _rentalRepository.Query()
                .GroupBy(r => r.MovieId)
                .Select(g => new
                {
                    MovieId = g.Key,
                    RentalCount = g.Count()
                })
                .OrderByDescending(x => x.RentalCount)
                .Take(top)
                .ToListAsync();

            // Deuxième base : récupérer les titres correspondants
            var movieIds = rentalCounts
                .Select(x => x.MovieId)
                .ToList();

            var movies = await _movieRepository.Query()
                .Where(m => movieIds.Contains(m.Id))
                .ToListAsync();

            return rentalCounts
                .Join(
                    movies,
                    count => count.MovieId,
                    movie => movie.Id,
                    (count, movie) => new MostRentedMovieVm
                    {
                        MovieName = movie.Name,
                        RentalCount = count.RentalCount
                    })
                .ToList();
        }

        // 11. Contains : films jamais loués
        // Deux contextes différents
        public async Task<IEnumerable<Movie>> GetNeverRentedMoviesAsync()
        {
            // Récupérer les identifiants des films loués
            var rentedMovieIds = await _rentalRepository.Query()
                .Select(r => r.MovieId)
                .Distinct()
                .ToListAsync();

            // Récupérer les films dont l'identifiant
            // n'existe pas dans la liste des films loués
            return await _movieRepository.Query()
                .Where(m => !rentedMovieIds.Contains(m.Id))
                .ToListAsync();
        }

        // 12. GroupJoin, Count et Average
        // Calculer la moyenne des locations par client,
        // en comptant également les clients sans location
        public async Task<double> GetAverageRentalsPerCustomerAsync()
        {
            var rentalCounts = _customerRepository.Query()
                .GroupJoin(
                    _rentalRepository.Query(),
                    customer => customer.Id,
                    rental => rental.CustomerId,
                    (customer, rentals) => rentals.Count()
                );

            if (!await _customerRepository.Query().AnyAsync())
                return 0;

            return await rentalCounts.AverageAsync();
        }
    }
}