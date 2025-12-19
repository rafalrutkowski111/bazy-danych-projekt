using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class User
    {
        public int Id { get; set; }

        public  required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public List<Address> Addresses { get; set; } = new();
        public List<Cart> Carts { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
        public List<Log> Logs { get; set; } = new();
    }
}
