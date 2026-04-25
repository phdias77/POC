using Microsoft.EntityFrameworkCore;

namespace POC.Models
{
    public class AppDbContext : DbContext
     {
       public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Veiculo> veiculos{ get; set; }


    }
   
}
