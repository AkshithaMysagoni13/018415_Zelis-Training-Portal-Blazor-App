using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnologyLibrary.Models
{
    public class ZelisTechnologyDBContext : DbContext
    {
        public ZelisTechnologyDBContext()
        {
        }
        public ZelisTechnologyDBContext(DbContextOptions<ZelisTechnologyDBContext> options) : base(options)
        {
        }

        public DbSet<Technology> Technologies { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ZelisTechnologyDB;Integrated Security=True;");
            //optionsBuilder.UseSqlServer("Server=tcp:trainingportal-akhi.database.windows.net,1433;Database=ZelisTechnologyDB;User ID=Akhi;Password=Akshitha@13;Encrypt=True;TrustServerCertificate=False;Connection Timeout=180;");
        }
    }
}
