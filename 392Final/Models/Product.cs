using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace _392Final.Models
{
    [BsonIgnoreExtraElements]
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;

        [BsonElement("price")]
        public double Price { get; set; }

        [BsonElement("category")]
        public string Category { get; set; } = string.Empty;

        [BsonElement("inStock")]
        public bool InStock { get; set; }

        [BsonElement("tags")]
        public List<string>? Tags { get; set; }

        [BsonElement("specifications")]
        public BsonDocument? Specifications { get; set; }

        [BsonElement("reviews")]
        public List<BsonDocument>? Reviews { get; set; }

        [BsonElement("discount")]
        [BsonIgnoreIfNull]
        public double? Discount { get; set; }
    }
}
