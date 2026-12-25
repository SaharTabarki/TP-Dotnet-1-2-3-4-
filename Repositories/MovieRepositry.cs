using ASPCoreFirstApp.Data;
using ASPCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPCoreFirstApp.Repositories
{
    public class MovieRepository
        : GenericRepository<Movie, ApplicationDbContext>,
          IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId)
        {
            return await _dbSet
                .Where(m => m.GenreId == genreId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetAvailableAsync()
        {
            return await _dbSet
                .Where(m => m.IsAvailable)
                .Include(m => m.Genre)
                .ToListAsync();
        }
    }
}