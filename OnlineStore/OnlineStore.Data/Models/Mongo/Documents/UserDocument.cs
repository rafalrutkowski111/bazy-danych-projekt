using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace OnlineStore.Data.Models.Mongo.Documents
{
    public class UserDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime RegisteredAt { get; set; }

        public List<AddressDocument> Addresses { get; set; } = new();
        public List<CartItemDocument> Cart { get; set; } = new();
        public List<OrderDocument> Orders { get; set; } = new();
        public List<LogDocument> Logs { get; set; } = new();
    }
}
