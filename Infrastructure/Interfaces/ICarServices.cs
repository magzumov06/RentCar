using Domain.DTOs.Cars;
using Infrastructure.Responce;
namespace Infrastructure.Interfaces;

public interface ICarServices
{
    Responce<string> CreateCar(CreateCarDto car);
    Responce<string> UpdateCar(UpdateCarDto cars);
    Responce<string> DeleteCar(int id);
    Responce<List<GetCarDto>> GetCars();
    Responce<GetCarDto> GetCarsById(int id);
}