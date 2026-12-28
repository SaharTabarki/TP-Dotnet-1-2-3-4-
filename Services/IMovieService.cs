using ASPCoreFirstApp.Models;
using ASPCoreFirstApp.ViewModels;

namespace ASPCoreFirstApp.Services
{
    public interface IMovieService
    {
        // I.4 - Requêtes de base

        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId);

        Task<IEnumerable<Movie>> GetAllMoviesOrderedAsync();

        Task<IEnumerable<Movie>> GetMoviesByGenreIdAsync(int genreId);

        Task<IEnumerable<Movie>> GetAvailableMoviesByGenreAsync(
            int genreId,
            int pageNumber,
            int pageSize);


        // I.5 - LINQ avancé

        // Q5 : Projection avec Select
        Task<IEnumerable<MovieListItemVm>> GetMovieListAsync();

        // Q6 : GroupBy, Count, OrderByDescending
        Task<IEnumerable<GenreMovieCountVm>> GetMovieCountByGenreAsync();

        // Q7 : Where et filtres dynamiques
        Task<IEnumerable<Movie>> SearchAsync(
            string? keyword,
            int? genreId,
            bool onlyAvailable);

        // Q8 : Any
        Task<bool> CanDeleteGenreAsync(int genreId);

        // Q9 : OrderByDescending et Take
        Task<IEnumerable<Rental>> GetLastRentalsAsync(
            int customerId,
            int n);

        // Q10 : GroupBy, Count et Take
        Task<IEnumerable<MostRentedMovieVm>> GetMostRentedMoviesAsync(
            int top);

        // Q11 : Contains et deux contextes
        Task<IEnumerable<Movie>> GetNeverRentedMoviesAsync();

        // Q12 : GroupJoin, Count et Average
        Task<double> GetAverageRentalsPerCustomerAsync();
    }
}