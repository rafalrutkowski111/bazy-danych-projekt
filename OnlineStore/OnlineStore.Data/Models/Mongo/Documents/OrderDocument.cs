using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;

namespace OnlineStore.Data.Models.Mongo.Documents
{
    public class OrderDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }
        public string OrderNumber { get; set; }

        public AddressDocument DeliveryAddress { get; set; }

        public List<OrderItemDocument> Items { get; set; } = new();

        public decimal Total { get; set; }
    }
}
