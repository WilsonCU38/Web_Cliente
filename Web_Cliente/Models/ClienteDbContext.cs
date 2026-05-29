using Microsoft.EntityFrameworkCore;

namespace Web_Cliente.Models
{
    public class ClienteDbContext : DbContext
    {
        public ClienteDbContext(DbContextOptions option) : base(option)
        {
            
        }

        public DbSet<ClienteModel> Cliente { get; set; }
    }
}
