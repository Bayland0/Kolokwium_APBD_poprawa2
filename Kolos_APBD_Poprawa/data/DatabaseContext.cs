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
        modelBuilder.Entity<Visits>().HasData(new List<Visits>()
        {
           new Visits { visit_id = 124125, client_id = 35236, mechanic_id = 6894363},
           new Visits { visit_id = 6424125, client_id = 35235, mechanic_id = 6894315}
        });
        
     
        modelBuilder.Entity<Services>().HasData(new List<Services>()
        {
          new Services{service_id = 135315, name = "siemam"},
          new Services{service_id = 135315, name = "siemam"},
        });

        modelBuilder.Entity<VisitServices>().HasData(new List<VisitServices>()
        {
            new VisitServices{ service_id = 35135, visit_id = 42642},
            new VisitServices{ service_id = 354635, visit_id = 426352}
        });

        modelBuilder.Entity<Mechanic>().HasData(new List<Mechanic>()
        {
            new Mechanic{ mechanic_id = 354635, first_name = "George"},
            new Mechanic{ mechanic_id = 35415356, first_name = "Andrew"}
        });

        modelBuilder.Entity<Client>().HasData(new List<Client>()
        {
            new Client{ client_id = 3546235, first_name = "George"},
            new Client{ client_id = 3546235, first_name = "Andrew"}
        });

    }
}