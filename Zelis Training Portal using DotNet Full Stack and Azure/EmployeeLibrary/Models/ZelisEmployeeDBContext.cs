using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLibrary.Models
{
    public class ZelisEmployeeDBContext : DbContext
    {
        public ZelisEmployeeDBContext()
        {

        }
        public ZelisEmployeeDBContext(DbContextOptions<ZelisEmployeeDBContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)

        {

            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ZelisEmployeeDB;Integrated Security=True;");
            //optionsBuilder.UseSqlServer("Server=tcp:zelistrainingportal-akhi.database.windows.net,1433;Database=ZelisEmployeeDB;User ID=Akhi;Password=Akshitha@13;Encrypt=True;TrustServerCertificate=False;Connection Timeout=180;");
        }
    }
}
