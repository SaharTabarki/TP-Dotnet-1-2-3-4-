using MongoDB.Driver;
using ASPCoreFirstApp.Models.MongoDB;
using ASPCoreFirstApp.Settings;


namespace ASPCoreFirstApp.Services;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(
        IMongoClient mongoClient,
        Microsoft.Extensions.Options.IOptions<MongoDbSettings> options)
    {
        var settings = options.Value;

        var database = mongoClient.GetDatabase(settings.DatabaseName);

        _reviews = database.GetCollection<Review>(
            settings.ReviewsCollectionName);
    }
    //ajouter un avis
    public async Task CreateAsync(Review review)
{
    await _reviews.InsertOneAsync(review);
}
public async Task<List<Review>> GetAllAsync()
{
    return await _reviews.Find(_ => true).ToListAsync();
}


}