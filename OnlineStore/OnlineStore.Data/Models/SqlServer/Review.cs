using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class Review
    {
        public int Id { get; set; }
        public  int Rating { get; set; }
        public required string Comment { get; set; }
        public DateTime ReviewDate { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
