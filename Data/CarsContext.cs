using Microsoft.EntityFrameworkCore;
using Assignment10._3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Runtime.InteropServices.JavaScript.JSType;



namespace Assignment10._3.Data
{
    public class CarsContext : DbContext
    {
        
        public DbSet<Car> Cars { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=(localdb)\\MSSQLLocalDB;initial catalog=Assignment103DB;integrated security=True;encrypt=False;trustservercertificate=True;MultipleActiveResultSets=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

            modelBuilder.Entity<Car>().HasData(
                    new Car { VIN = 101, Year = 2015, Make = "Toyota", Model = "Corolla", Price = 40000 }
                    );
        }

    }
}
