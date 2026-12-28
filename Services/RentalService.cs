using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Repositories;
using ASPCoreFirstApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly IGenericRepository<Rental, RentalDbContext>
            _rentalRepository;

        private readonly IGenericRepository<Movie, ApplicationDbContext>
            _movieRepository;

        public RentalService(
            IGenericRepository<Rental, RentalDbContext> rentalRepository,
            IGenericRepository<Movie, ApplicationDbContext> movieRepository)
        {
            _rentalRepository = rentalRepository;
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<RentalHistoryItemVm>>
            GetRentalHistoryAsync(int customerId)
        {
            // Première requête : récupérer les locations du client.
            var rentals = await _rentalRepository.Query()
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .ToListAsync();

            if (!rentals.Any())
            {
                return Enumerable.Empty<RentalHistoryItemVm>();
            }

            // Extraire les identifiants des films.
            var movieIds = rentals
                .Select(r => r.MovieId)
                .Distinct()
                .ToList();

            // Deuxième requête : récupérer les films concernés.
            var movies = await _movieRepository.Query()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            // Associer les locations et les films en mémoire.
            var history = rentals
                .Where(r => movies.ContainsKey(r.MovieId))
                .Select(r => new RentalHistoryItemVm
                {
                    MovieName = movies[r.MovieId],
                    RentedAt = r.RentedAt
                })
                .ToList();

            return history;
        }
    }
}