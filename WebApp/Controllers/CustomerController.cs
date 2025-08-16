using Domain.DTOs.Cars;
using Domain.DTOs.Customers;
using Infrastructure.Interfaces;
using Infrastructure.Responce;
using Microsoft.AspNetCore.Mvc;
namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController(ICustomerSevices services):ControllerBase
{
    [HttpPost]
    public Responce<string> CreateCustomer(CreateCustomerDto customer)
    {
        return services.CreateCustomer(customer);
    }

    [HttpPut]
    public Responce<string> UpdateCustomer(UpdateCustomerDto customer)
    {
        return services.UpdateCustomer(customer);
    }

    [HttpDelete]
    public Responce<string> DeleteCustomer(int id)
    {
        return services.DeleteCustomer(id);
    }

    [HttpGet]
    public Responce<List<GetCustomerDto>> GetCustomers()
    {
        return services.GetCustomers();
    }

    [HttpGet("{id}")]
    public Responce<GetCustomerDto> GetCustomer(int id)
    {
        return services.GetCustomersById(id);
    }
    
}