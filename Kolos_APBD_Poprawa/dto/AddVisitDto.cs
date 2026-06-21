using Kolos_APBD_Poprawa.entities;

namespace Kolos_APBD_Poprawa.dto;

public class AddVisitDto
{
    public int clientId { get; set; }
    public string mechanicLicenceNumber { get; set; }
    public List<Services> services { get; set; }
    public string serviceName { get; set; }
    public double serviceFee { get; set; }
}

