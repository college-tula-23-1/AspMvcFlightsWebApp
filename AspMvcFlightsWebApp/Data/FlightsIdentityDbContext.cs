using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AspMvcFlightsWebApp.Data
{
    public class FlightsIdentityDbContext : IdentityDbContext<FlightsUser>
    {
        public FlightsIdentityDbContext(DbContextOptions<FlightsIdentityDbContext> options) 
            : base(options) { }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);

        //    var config = new ConfigurationBuilder().AddJsonFile("appsettings.json")
        //                                           .SetBasePath(Directory.GetCurrentDirectory())
        //                                           .Build();
        //    optionsBuilder.UseSqlServer(config.GetConnectionString("DefaultConnection"));
        //}
    }
}
