
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class ProductVariant
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Code { get; set; }
        public  decimal Price { get; set; }
        public  int Quantity { get; set; }
        public required string Value { get; set; }


        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public List<OrderItem> OrderItems { get; set; } = new();
        public List<CartItem> CartItems { get; set; } = new();
    }
}
