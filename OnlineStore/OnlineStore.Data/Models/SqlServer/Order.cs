using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class Order
    {
        public int Id { get; set; }
        public required DateTime OrderDate { get; set; }
        public required decimal TotalAmount { get; set; } // nie ma w dokmentacji, ale potrzbne pole
        public required string Status { get; set; }
        public required string OrderNumber { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
        public int AddressId { get; set; }
        public Address? Address { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new();
    }
}
