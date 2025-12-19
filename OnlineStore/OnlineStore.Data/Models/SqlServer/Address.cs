using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class Address
    {
        public int Id { get; set; } // klucze i typy proste nie zmieniamy
        public required string City { get; set; } //required powinno być dla pól wyamganych 
        public required string Street { get; set; }
        public required string PostalCode { get; set; }
        public required string Country { get; set; }
        public required string AddressType { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; } // dla pól nawigacyjnych w obu encjach dajemy ?

        public List<Order> Orders { get; set; } = new(); //dla list dajemy = new();
    }
}
