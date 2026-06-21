using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kolos_APBD_Poprawa.entities;

[Table("Visit_Service")]
[PrimaryKey(nameof(VisitId), nameof(ServiceId))]
public class VisitServices
{
    
    [ForeignKey(nameof(Services))]
    public int ServiceId { get; set; }
    
    [ForeignKey(nameof(Visits))]
    public int VisitId { get; set; }
    
    [Column(TypeName = "numeric(10, 2)")]
    public double ServiceFee {get; set;}
    
    public Visits Visit { get; set; } = null!;
    
    public Services Service { get; set; } = null!;
}