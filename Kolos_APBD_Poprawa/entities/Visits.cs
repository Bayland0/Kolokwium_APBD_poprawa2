using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolos_APBD_Poprawa.entities;

[Table("Visit")]
public class Visits
{
    [Key]
    public int visit_id { get; set; }
    
    [ForeignKey(nameof(Client))]
    public int client_id { get; set; }
    
    [ForeignKey(nameof(Mechanic))]
    public int mechanic_id { get; set; }
    
    [Column(TypeName = "datetime")]
    public DateTime? date { get; set; }
    
    public Client client { get; set; } =  null!;
    
    public Mechanic mechanic { get; set; } =  null!;
    
    public ICollection<Visits> visits { get; set; } = [];
    
}