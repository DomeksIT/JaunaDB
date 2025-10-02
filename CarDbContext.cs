using CarConsoleApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CarConsoleApp;

public class CarDbContext : DbContext
{
    public DbSet<Car> Cars { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<Dealer> Dealers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=cars.db");
    }
}
