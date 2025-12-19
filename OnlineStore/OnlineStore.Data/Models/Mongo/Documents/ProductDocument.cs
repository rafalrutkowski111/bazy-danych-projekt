using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace OnlineStore.Data.Models.Mongo.Documents
{
    public class ProductDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int StockAvailable { get; set; }

        public string Category { get; set; }
        public string Brand { get; set; }

        public List<ProductVariantDocument> Variants { get; set; } = new();
        public List<ReviewDocument> Reviews { get; set; } = new();
    }
}
