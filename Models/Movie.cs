
namespace ASPCoreFirstApp.Models;

public class Movie
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    // Foreign Key
    public int GenreId { get; set; }

    // Navigation property
    public Genre? Genre { get; set; }
     public bool IsAvailable { get; set; } = true;
}
