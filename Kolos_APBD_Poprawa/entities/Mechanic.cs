using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolos_APBD_Poprawa.entities;

[Table("Mechanic")]
public class Mechanic
{
    [Key]
    public int mechanic_id { get; set; }
    
    [MaxLength(100)] public string first_name { get; set; } = null!;

    [MaxLength(100)] public string last_name { get; set; } = null!;
    
    [MaxLength(14)] public string licence_number { get; set; } = null!;
    
    public ICollection<Visits> visits { get; set; } = [];
    
}