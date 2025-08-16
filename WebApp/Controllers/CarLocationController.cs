using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Responce;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarLocationController(ICarLocationServices service):ControllerBase
{
    [HttpPost]
    public Responce<string> CreateCarLocation(int CarId, int LocationId)
    {
        return service.CreateCarLocation(CarId, LocationId);
    }

    [HttpDelete]
    public Responce<string> DeleteCarLocation(int CarId, int LocationId)
    {
        return service.DeleteCarLocation(CarId, LocationId);
    }

    [HttpGet]
    public Responce<List<CarLocations>> GetCarLocations(int LocationId)
    {
        return service.GetCarLocations(LocationId);
    }
}