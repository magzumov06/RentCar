using Domain.DTOs.Customers;
using Infrastructure.Responce;
namespace Infrastructure.Interfaces;

public interface ICustomerSevices
{
    Responce<string> CreateCustomer(CreateCustomerDto customer);
    Responce<string> UpdateCustomer(UpdateCustomerDto customer);
    Responce<string> DeleteCustomer(int id);
    Responce<List<GetCustomerDto>> GetCustomers();
    Responce<GetCustomerDto> GetCustomersById(int id);
}