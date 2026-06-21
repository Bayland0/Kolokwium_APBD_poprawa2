using Kolos_APBD_Poprawa.data;
using Kolos_APBD_Poprawa.dto;
using Kolos_APBD_Poprawa.exceptions;

namespace Kolos_APBD_Poprawa.services;

public class DbService : IDbService
{
    
    private readonly DatabaseContext _context;


    public DbService(DatabaseContext context)
    {
        
        _context = context;
    }


    public async Task<GetVisitsInfoDto> GetVisitsInfo(int id)
    {
        var visits = await _context.Visits.FindAsync(id);
        
        if (visits == null)
        {
            throw new NotFoundException("nie znaleziono characteru o id:" + id);
        }
        
        var dto = new GetVisitsInfoDto
        {
            date = DateTime.Now.ToString(),
            client = visits.Client,
            firstName = visits.Client.FirstName,
            lastName = visits.Client.LastName,
            dateOfBirth = visits.Client.DateOfBirth.ToString(),
            mechanic = visits.MechanicId,
            licenceNumber = visits.Mechanic.LicenceNumber,
            name = visits.Mechanic.FirstName,

        };



        return dto;
    }



    public Task AddVisitDto(string lastName)
    {
        throw new NotImplementedException();
    }

    public Task<GetVisitsInfoDto> GetVisitsInfo()
    {
        throw new NotImplementedException();
    }
}