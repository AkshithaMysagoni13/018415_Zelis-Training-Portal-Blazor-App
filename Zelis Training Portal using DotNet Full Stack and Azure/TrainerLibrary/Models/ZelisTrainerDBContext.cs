using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainerLibrary.Models
{
    public class ZelisTrainerDBContext : DbContext
    {
        public ZelisTrainerDBContext()
        {

        }
        public ZelisTrainerDBContext(DbContextOptions<ZelisTrainerDBContext> options) : base(options)
        {
        }

        public DbSet<Trainer> Trainers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ZelisTrainerDB;Integrated Security=True;");
            //optionsBuilder.UseSqlServer("Server=tcp:trainingportal-akhi.database.windows.net,1433;Database=ZelisTrainerDB;User ID=Akhi;Password=Akshitha@13;Encrypt=True;TrustServerCertificate=False;Connection Timeout=180;");
        }
    }
}
