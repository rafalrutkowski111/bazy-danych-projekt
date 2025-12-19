using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OnlineStore.Data.Models.Mongo.Documents
{
    public class ReviewDocument
    {
        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; }

        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
