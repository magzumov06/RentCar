using Domain.DTOs.Cars;
using Infrastructure.Interfaces;
using Infrastructure.Responce;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarController(ICarServices services):ControllerBase
{
    [HttpPost]
    public Responce<string> Create(CreateCarDto car)
    {
        return services.CreateCar(car);
    }
    [HttpPut]
    public Responce<string> UpdateCar(UpdateCarDto car)
    {
        return services.UpdateCar(car);
    }

    [HttpDelete]
    public Responce<string> DeleteCar(int id)
    {
        return services.DeleteCar(id);
    }
    [HttpGet]
    public Responce<List<GetCarDto>> GetCars()
    {
        return services.GetCars();
    }

    [HttpGet("{id}")]
    public Responce<GetCarDto> GetCarById(int id)
    {
        return services.GetCarsById(id);
    }
}