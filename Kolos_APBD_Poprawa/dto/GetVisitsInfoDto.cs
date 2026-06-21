using Kolos_APBD_Poprawa.entities;

namespace Kolos_APBD_Poprawa.dto;

public class GetVisitsInfoDto
{
    public string date { get; set; }
    public Client client { get; set; }
    public Mechanic mechanic { get; set; }
    public VisitServices[] visitServices { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string dateOfBirth { get; set; }
    public int mechanicId { get; set; }
    public string licenceNumber { get; set; }
    public string name { get; set; }
    public double serviceFee { get; set; }
}


