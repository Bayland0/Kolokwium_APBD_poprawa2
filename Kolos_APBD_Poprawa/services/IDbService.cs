using Kolos_APBD_Poprawa.dto;

namespace Kolos_APBD_Poprawa.services;

public interface IDbService
{
    public Task<GetVisitsInfoDto> GetVisitsInfo(int id);
    public Task AddVisitDto(string lastName);
}