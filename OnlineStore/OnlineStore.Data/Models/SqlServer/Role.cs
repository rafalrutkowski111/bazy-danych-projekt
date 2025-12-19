using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineStore.Data.Models.SqlServer
{
    public class Role
    {
        public int Id { get; set; }
        public required string Name { get; set; }

        public List<User> Users { get; set; } = new();
    }
}
