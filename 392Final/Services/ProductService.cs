using MongoDB.Driver;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using _392Final.Models;

namespace _392Final.Services
{
    public class ProductService
    {
        private readonly IMongoCollection<Product> _products;
        private readonly IMongoCollection<BsonDocument> _rawProducts;

        public ProductService(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDBSettings:ConnectionString"]
                ?? throw new InvalidOperationException("MongoDBSettings:ConnectionString is not configured.");
            var databaseName = configuration["MongoDBSettings:DatabaseName"]
                ?? throw new InvalidOperationException("MongoDBSettings:DatabaseName is not configured.");
            var collectionName = configuration["MongoDBSettings:CollectionName"]
                ?? "products";
            var username = configuration["MongoDBSettings:Username"] ?? configuration["MONGODB_USERNAME"];
            var password = configuration["MongoDBSettings:Password"] ?? configuration["MONGODB_PASSWORD"];
            var authSource = configuration["MongoDBSettings:AuthSource"] ?? "admin";

            var clientSettings = MongoClientSettings.FromConnectionString(connectionString);

            // If the connection string has no credential, allow username/password from config or env.
            if (clientSettings.Credential is null &&
                !string.IsNullOrWhiteSpace(username) &&
                !string.IsNullOrWhiteSpace(password))
            {
                clientSettings.Credential = MongoCredential.CreateCredential(authSource, username, password);
            }

            var client = new MongoClient(clientSettings);
            var database = client.GetDatabase(databaseName);
            _products = database.GetCollection<Product>(collectionName);
            _rawProducts = database.GetCollection<BsonDocument>(collectionName);
        }

        // Create
        public async Task CreateAsync(Product product) =>
            await _products.InsertOneAsync(product);

        // Read all
        public async Task<List<Product>> GetAllAsync()
        {
            var rawDocs = await _rawProducts.Find(_ => true).ToListAsync();
            var products = new List<Product>();

            foreach (var doc in rawDocs)
            {
                // Supports a wrapper format: { database, collection, documents: [ ... ] }
                if (doc.Contains("documents") && doc["documents"].IsBsonArray)
                {
                    foreach (var item in doc["documents"].AsBsonArray)
                    {
                        if (!item.IsBsonDocument)
                        {
                            continue;
                        }

                        var productDoc = item.AsBsonDocument;
                        var product = BsonSerializer.Deserialize<Product>(productDoc);
                        if (string.IsNullOrWhiteSpace(product.Id) && productDoc.Contains("_id"))
                        {
                            product.Id = productDoc["_id"].ToString();
                        }

                        products.Add(product);
                    }

                    continue;
                }

                var directProduct = BsonSerializer.Deserialize<Product>(doc);
                if (string.IsNullOrWhiteSpace(directProduct.Id) && doc.Contains("_id"))
                {
                    directProduct.Id = doc["_id"].ToString();
                }

                products.Add(directProduct);
            }

            return products;
        }

        // Read by ID
        public async Task<Product?> GetByIdAsync(string id) =>
            await _products.Find(p => p.Id == id).FirstOrDefaultAsync();

        // Update product details
        public async Task UpdateAsync(string id, string name, double price, string category, bool inStock, double? discount)
        {
            var update = Builders<Product>.Update
            .Set(p => p.Name, name)
                .Set(p => p.Price, price)
                .Set(p => p.Category, category)
                .Set(p => p.InStock, inStock)
                .Set(p => p.Discount, discount);

            await _products.UpdateOneAsync(p => p.Id == id, update);
        }

        // Delete
        public async Task DeleteAsync(string id) =>
            await _products.DeleteOneAsync(p => p.Id == id);
    }
}
