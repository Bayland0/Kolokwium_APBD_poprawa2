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