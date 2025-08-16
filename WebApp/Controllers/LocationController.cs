using Domain.DTOs.Location;
using Infrastructure.Interfaces;
using Infrastructure.Responce;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationController(ILocationServices services):ControllerBase
{
    [HttpPost]
    public Responce<string> CreateLocation(CreateLocationDto dto)
    {
        return services.CreateLocation(dto);
    }

    [HttpPut]
    public Responce<string> UpdateLocation(UpdateLocationDto dto)
    {
        return services.UpdateLocation(dto);
    }

    [HttpDelete]
    public Responce<string> DeleteLocation(int id)
    {
        return services.DeleteLocation(id);
    }
    [HttpGet]
    public Responce<List<GetLocationDto>> GetLocations()
    {
        return services.GetLocations();
    }

    [HttpGet("{id}")]
    public Responce<GetLocationDto> GetLocationById(int id)
    {
        return services.GetLocationsById(id);
    }
}