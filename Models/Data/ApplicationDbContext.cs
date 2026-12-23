
using Microsoft.EntityFrameworkCore;
using ASPCoreFirstApp.Models;
using System.Text.Json;

namespace ASPCoreFirstApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Construire le chemin vers le fichier JSON
            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "Models",
                "Data",
                "Seed",
                "genres.json"
            );

            // 2. Lire le contenu du fichier
            var json = File.ReadAllText(filePath);

            // 3. Transformer le JSON en liste d'objets Genre
            var genres = JsonSerializer.Deserialize<List<Genre>>(json)
                         ?? new List<Genre>();

            // 4. Déclarer les données initiales
            modelBuilder.Entity<Genre>().HasData(genres);
              modelBuilder.Entity<Movie>().HasData(
        new Movie
        {
            Id = 1,
            Name = "Gladiator",
            GenreId = 1,
            IsAvailable = true
        },
        new Movie
        {
            Id = 2,
            Name = "Inception",
            GenreId = 3,
            IsAvailable = true
        },
        new Movie
        {
            Id = 3,
            Name = "Interstellar",
            GenreId = 3,
            IsAvailable = true
        });
        }
    }
}