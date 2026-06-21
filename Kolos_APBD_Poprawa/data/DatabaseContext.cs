using Kolos_APBD_Poprawa.entities;
using Microsoft.EntityFrameworkCore;

namespace Kolos_APBD_Poprawa.data;


public class DatabaseContext : DbContext
{
    public DbSet<Visits> Visits { get; set; }
    public DbSet<Services> Services { get; set; }
    public DbSet<VisitServices> VisitServices { get; set; }
    public DbSet<Mechanic> Mechanics { get; set; }
    public DbSet<Client> Clients { get; set; }
    
    
    protected DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
    }
}