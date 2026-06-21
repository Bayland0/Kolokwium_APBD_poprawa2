using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolos_APBD_Poprawa.entities;

[Table("Service")]
public class Services
{
    [Key]
    public int service_id { get; set; }
    
    [MaxLength(100)]
    public string name { get; set; } = null!;
    
    [Column(TypeName = "numeric(10, 2)")]
    public double base_fee {get; set;}
    
    public ICollection<Visits> visits { get; set; } = [];
}