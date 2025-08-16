using Domain.Entities;
using Infrastructure.Responce;
namespace Infrastructure.Interfaces;

public interface ICarLocationServices
{
    Responce<string> CreateCarLocation(int CarId, int LocationId);
    Responce<string> DeleteCarLocation(int CarId, int LocationId);
    Responce<List<CarLocations>> GetCarLocations(int LocationId);
}