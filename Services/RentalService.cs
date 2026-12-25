
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.Data;

namespace ASPCoreFirstApp.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalogContext;
        private readonly RentalDbContext _rentalContext;

        public RentalService(
            ApplicationDbContext catalogContext,
            RentalDbContext rentalContext)
        {
            _catalogContext = catalogContext;
            _rentalContext = rentalContext;
        }

        public async Task<(bool Success, string? ErrorMessage)> RentMovieAsync(
            int movieId,
            int customerId)
        {
            // 1. Chercher le film dans la base Catalogue
            var movie = await _catalogContext.Movies
                .FirstOrDefaultAsync(m => m.Id == movieId);

            if (movie == null)
            {
                return (false, "Le film demandé n'existe pas.");
            }

            // 2. Vérifier la disponibilité
            if (!movie.IsAvailable)
            {
                return (false, "Ce film n'est plus disponible.");
            }

            // 3. Vérifier l'existence du client
            var customer = await _rentalContext.Customers
                .FirstOrDefaultAsync(c => c.Id == customerId);

            if (customer == null)
            {
                return (false, "Le client demandé n'existe pas.");
            }

            // 4. Créer la location dans la base Rental
            var rental = new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.Now
            };

            _rentalContext.Rentals.Add(rental);

            await _rentalContext.SaveChangesAsync();

            // 5. Rendre le film indisponible dans la base Catalogue
            movie.IsAvailable = false;

            try
            {
                await _catalogContext.SaveChangesAsync();

                return (true, null);
            }
            catch (DbUpdateException)
            {
                // Compensation : supprimer la location
                // si la mise à jour du catalogue échoue.
                _rentalContext.Rentals.Remove(rental);
                await _rentalContext.SaveChangesAsync();

                return (
                    false,
                    "La location a échoué lors de la mise à jour du catalogue."
                );
            }
        }
    }
}
