using Domain.DTOs.Location;
using Domain.DTOs.Rentals;
using Infrastructure.Interfaces;
using Infrastructure.Responce;
using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RentalController(IRentalServices service):ControllerBase
{
    [HttpPost]
    public Responce<string> Create(CreateRentalDto rental)
    {
        return service.CreateRental(rental);
    }

    [HttpGet]
    public Responce<List<GetRentalDto>> GetRentals()
    {
        return service.GetRentals();
    }

    [HttpGet("{id}")]
    public Responce<GetRentalDto> GetRentalsById(int id)
    {
        return service.GetRentalsById(id);
    }
}