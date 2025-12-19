using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.Postgres
{
    public class Address
    {
        public int Id { get; set; }
        public required string City { get; set; }
        public required string Street { get; set; }
        public required string PostalCode { get; set; }
        public required string Country { get; set; }
        public required string AddressType { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public List<Order> Orders { get; set; } = new();
    }
}
