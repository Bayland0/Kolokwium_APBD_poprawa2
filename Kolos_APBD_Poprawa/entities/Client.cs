using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolos_APBD_Poprawa.entities;


[Table("Client")]
public class Client
{
    
    [Key]
    public int client_id { get; set; }

    [MaxLength(100)] public string first_name { get; set; } = null!;

    [MaxLength(100)] public string last_name { get; set; } = null!;
    
    [Column(TypeName = "datetime")]
    public DateTime? created_at { get; set; }

    public ICollection<Visits> visits { get; set; } = [];
}