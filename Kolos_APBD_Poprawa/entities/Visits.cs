using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolos_APBD_Poprawa.entities;

[Table("Visit")]
public class Visits
{
    [Key]
    public int VisitId { get; set; }
    
    [ForeignKey(nameof(entities.Client))]
    public int ClientId { get; set; }
    
    [ForeignKey(nameof(entities.Mechanic))]
    public Mechanic MechanicId { get; set; }
    
    [Column(TypeName = "datetime")]
    public DateTime? Date { get; set; }
    
    public Client Client { get; set; } =  null!;
    
    public Mechanic Mechanic { get; set; } =  null!;
    
    public ICollection<Visits> visits { get; set; } = [];
    
}