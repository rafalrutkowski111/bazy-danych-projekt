using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OnlineStore.Data.Models.Mongo.Documents
{
    public class OrderItemDocument
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string ProductId { get; set; }

        public string ProductName { get; set; }

        public ProductVariantDocument Variant { get; set; }

        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
