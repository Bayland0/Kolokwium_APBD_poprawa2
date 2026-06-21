using Kolos_APBD_Poprawa.dto;
using Kolos_APBD_Poprawa.exceptions;
using Kolos_APBD_Poprawa.services;
using Microsoft.AspNetCore.Mvc;

namespace Kolos_APBD_Poprawa.controllers;

[ApiController]
[Microsoft.AspNetCore.Components.Route("api")]
public class ApiController : ControllerBase
{
    private readonly IDbService dbService;

    public ApiController(IDbService dbService)
    {
        this.dbService = dbService;
    }

    
    
    [HttpGet("{visits:int}")]
    public async Task<IActionResult> getProfessors([FromQuery] int visitId)
    {
        try
        {

            return Ok(await dbService.GetVisitsInfo(visitId));
        }
        catch (NotFoundException)
        {
            return NotFound();
        }
        catch (InvalidArgumentException)
        {
            return BadRequest();
        }
    }
    
   
    [HttpPost("visits")]
    public async Task createCourse(AddVisitDto dto)
    {
        try
        {
            ;
        }
        catch(NotFoundException)
        {
            NotFound();
        } catch (InvalidArgumentException)
        { 
            BadRequest();
        }
    }

}