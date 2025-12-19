using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.Postgres
{
    public class Order
    {
        public int Id { get; set; }
        public required DateTime OrderDate { get; set; }
        public required decimal TotalAmount { get; set; }
        public required string Status { get; set; }
        public required string OrderNumber { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int AddressId { get; set; }
        public Address? Address { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
