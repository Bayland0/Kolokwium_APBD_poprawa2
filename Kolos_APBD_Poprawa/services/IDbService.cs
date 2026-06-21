using Kolos_APBD_Poprawa.dto;

namespace Kolos_APBD_Poprawa.services;

public interface IDbService
{
    public Task<AddVisitDto>  AddVisitDto(string lastName);
    public Task<GetVisitsInfoDto> GetVisitsInfo();
}