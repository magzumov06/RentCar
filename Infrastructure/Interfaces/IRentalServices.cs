
using Domain.DTOs.Rentals;
using Infrastructure.Responce;
namespace Infrastructure.Interfaces;

public interface IRentalServices
{
    Responce<string> CreateRental(CreateRentalDto rental);
    Responce<List<GetRentalDto>> GetRentals();
    Responce<GetRentalDto> GetRentalsById(int id);
}