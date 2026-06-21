using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Kolos_APBD_Poprawa.entities;


[Table("Client")]
public class Client
{
    
    [Key]
    public int ClientId { get; set; }

    [MaxLength(100)] public string FirstName { get; set; } = null!;

    [MaxLength(100)] public string LastName { get; set; } = null!;
    
    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }
    
    
    [Column(TypeName = "datetime")]
    public DateTime? DateOfBirth { get; set; }
    
    public ICollection<Visits> Visits { get; set; } = [];
}