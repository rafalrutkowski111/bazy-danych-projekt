using Microsoft.Extensions.Options;
using MongoDB.Driver;
using OnlineStore.Data.Models.Mongo.Documents;
using OnlineStore.Data.Settings;

namespace OnlineStore.Data.Contexts
{
    public class MongoContext
    {
        private readonly IMongoDatabase _database;

        public MongoContext(IOptions<MongoSettings> options)
        {
            var settings = options.Value;
            var client = new MongoClient(settings.ConnectionString);
            _database = client.GetDatabase(settings.DatabaseName);

            // DODANIE INDEXU
            var priceIndex = Builders<ProductDocument>
                .IndexKeys
                .Ascending(p => p.Price);

            Products.Indexes.CreateOne(
                new CreateIndexModel<ProductDocument>(priceIndex)
            );
        }

        public IMongoCollection<UserDocument> Users
            => _database.GetCollection<UserDocument>("users");

        public IMongoCollection<ProductDocument> Products
            => _database.GetCollection<ProductDocument>("products");
    }
}
