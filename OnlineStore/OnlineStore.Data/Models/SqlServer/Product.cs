using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        public List<Review> Reviews { get; set; } = new();
        public List<OrderItem> OrderItems { get; set; } = new();
        public List<ProductVariant> Variants { get; set; } = new();
        public List<CartItem> CartItems { get; set; } = new();
    }
}
