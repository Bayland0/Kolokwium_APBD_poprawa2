using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Kolos_APBD_Poprawa.entities;

[Table("Visit_Service")]
[PrimaryKey(nameof(Visits), nameof(Services))]
public class VisitServices
{
    
    [ForeignKey(nameof(Services))]
    public int service_id { get; set; }
    
    [ForeignKey(nameof(Visits))]
    public int visit_id { get; set; }
    
    [Column(TypeName = "numeric(10, 2)")]
    public double service_fee {get; set;}
    
    public Visits visit { get; set; } = null!;
    
    public Services service { get; set; } = null!;
}