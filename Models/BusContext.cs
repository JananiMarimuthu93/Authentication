using Microsoft.EntityFrameworkCore;

namespace AuthenticationSampleApplication.Models
{
    public class BusContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Bus> Bus {  get; set; }

        public BusContext()
        {

        }

        // Called during execution
        public BusContext(DbContextOptions<BusContext> options) : base(options)
        {

        }

        // Uncomment and configure this method if you want to setup your DB connection here
        /*
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=KDJ-LAPTOP\\SQLEXPRESS;database=WebAPI;Integrated Security=True;TrustServerCertificate=True;");
        }
        */

    }
}
