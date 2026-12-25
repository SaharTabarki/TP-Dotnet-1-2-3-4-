using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;

namespace ASPCoreFirstApp.Repositories
{
    public interface IMovieRepository
        : IGenericRepository<Movie, ApplicationDbContext>
    {
        Task<IEnumerable<Movie>> GetByGenreAsync(int genreId);

        Task<IEnumerable<Movie>> GetAvailableAsync();
    }
}